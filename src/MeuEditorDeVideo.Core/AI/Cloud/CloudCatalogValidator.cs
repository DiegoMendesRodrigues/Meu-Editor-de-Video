// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI.Cloud;

/// <summary>
/// Valida um <see cref="CloudCatalog"/> recebido (embutido ou baixado): formato, ids, referências e, principalmente, que o
/// catálogo só traz DADOS. Caminhos de endpoint são relativos (o host é fixo no adaptador) e links são HTTPS, de modo que um
/// catálogo adulterado não consegue mudar para onde o aplicativo envia dados nem chaves.
/// </summary>
public static class CloudCatalogValidator
{
    /// <summary>Versão do formato de catálogo que esta versão do aplicativo entende.</summary>
    public const int SupportedSchemaVersion = 1;

    /// <summary>Lista os problemas do catálogo; lista vazia = válido.</summary>
    public static IReadOnlyList<string> Validate(CloudCatalog catalog, DateTimeOffset now)
    {
        var errors = new List<string>();
        if (catalog.SchemaVersion != SupportedSchemaVersion)
            errors.Add($"Formato de catálogo {catalog.SchemaVersion} não é suportado (esperado {SupportedSchemaVersion}).");
        if (catalog.Version < 1) errors.Add("A versão do catálogo precisa ser positiva.");
        if (catalog.ValidUntil is { } until && until < now) errors.Add("O catálogo está vencido.");

        var manufacturers = Ids(errors, "fabricante", catalog.Manufacturers.Select(m => m.Id));
        var providers = Ids(errors, "provedor", catalog.Providers.Select(p => p.Id));
        var models = Ids(errors, "modelo", catalog.Models.Select(m => m.Id));
        var endpoints = Ids(errors, "endpoint", catalog.Endpoints.Select(e => e.Id));
        var accesses = Ids(errors, "acesso", catalog.Accesses.Select(a => a.Id));
        var pricing = Ids(errors, "perfil de preço", catalog.PricingProfiles.Select(p => p.Id));

        foreach (var p in catalog.Providers) Https(errors, $"provedor '{p.Id}'", p.DocumentationUrl, p.PrivacyUrl, p.TermsUrl);
        foreach (var m in catalog.Manufacturers) Https(errors, $"fabricante '{m.Id}'", m.Website);
        foreach (var m in catalog.Models)
            if (!manufacturers.Contains(m.ManufacturerId)) errors.Add($"Modelo '{m.Id}' cita o fabricante inexistente '{m.ManufacturerId}'.");

        foreach (var a in catalog.Accesses)
        {
            if (!models.Contains(a.ModelId)) errors.Add($"Acesso '{a.Id}' cita o modelo inexistente '{a.ModelId}'.");
            if (!providers.Contains(a.ProviderId)) errors.Add($"Acesso '{a.Id}' cita o provedor inexistente '{a.ProviderId}'.");
            if (string.IsNullOrWhiteSpace(a.ProviderModelId)) errors.Add($"Acesso '{a.Id}' sem identificador do modelo no provedor.");
            if (a.PricingProfileId is { } pp && !pricing.Contains(pp)) errors.Add($"Acesso '{a.Id}' cita o perfil de preço inexistente '{pp}'.");
            Https(errors, $"acesso '{a.Id}'", a.DocumentationUrl);
            foreach (var region in a.Regions)
                if (!CloudIdRules.IsValid(region)) errors.Add($"Acesso '{a.Id}' tem região inválida '{region}'.");
            if (a.Regions.Count != a.Regions.Distinct(StringComparer.Ordinal).Count()) errors.Add($"Acesso '{a.Id}' repete uma região.");
            foreach (var e in a.EndpointIds)
            {
                var endpoint = catalog.Endpoints.FirstOrDefault(x => x.Id == e);
                if (endpoint is null) errors.Add($"Acesso '{a.Id}' cita o endpoint inexistente '{e}'.");
                else if (endpoint.ProviderId != a.ProviderId) errors.Add($"Acesso '{a.Id}' usa o endpoint '{e}' de outro provedor.");
            }
            if (a.Availability == CloudAvailability.Available && !a.EndpointIds.Any(e => catalog.Endpoints.Any(x => x.Id == e && x.ValidatedAt is not null)))
                errors.Add($"Acesso '{a.Id}' está disponível sem nenhum endpoint validado.");
        }

        foreach (var e in catalog.Endpoints) ValidateEndpoint(errors, e, providers, models);

        foreach (var profile in catalog.PricingProfiles)
        {
            var metricIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in profile.Metrics)
            {
                if (!metricIds.Add(m.MetricId)) errors.Add($"Perfil de preço '{profile.Id}' repete a métrica '{m.MetricId}'.");
                if (m.UnitPrice < 0) errors.Add($"Preço negativo em '{profile.Id}/{m.MetricId}'.");
                if (string.IsNullOrWhiteSpace(m.Unit)) errors.Add($"Preço sem unidade em '{profile.Id}/{m.MetricId}'.");
                if (m.Currency.Length != 3 || !m.Currency.All(char.IsAsciiLetterUpper)) errors.Add($"Moeda inválida em '{profile.Id}/{m.MetricId}'.");
                Https(errors, $"preço '{profile.Id}/{m.MetricId}'", m.SourceUrl);
            }
        }
        return errors;
    }

    private static void ValidateEndpoint(List<string> errors, CloudEndpoint e, HashSet<string> providers, HashSet<string> models)
    {
        var who = $"Endpoint '{e.Id}'";
        if (!providers.Contains(e.ProviderId)) errors.Add($"{who} cita o provedor inexistente '{e.ProviderId}'.");
        if (e.ModelId is { } m && !models.Contains(m)) errors.Add($"{who} cita o modelo inexistente '{m}'.");
        if (!IsRelativePath(e.Path)) errors.Add($"{who} tem caminho inválido: use um caminho relativo iniciado por '/', sem host, esquema nem '..'.");
        if (e.HttpMethod is not ("GET" or "POST" or "PUT" or "DELETE" or "PATCH")) errors.Add($"{who} tem método HTTP inválido '{e.HttpMethod}'.");
        Https(errors, who, e.DocumentationUrl);

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in e.Parameters)
        {
            if (!names.Add(p.Name)) errors.Add($"{who} repete o parâmetro '{p.Name}'.");
            if (p.Type == CloudParameterType.Choice && p.Choices.Count == 0) errors.Add($"{who}: o parâmetro '{p.Name}' é uma escolha sem opções.");
            foreach (var mt in p.MediaTypes)
                if (p.Type != CloudParameterType.Asset || mt.Length == 0 || mt != mt.ToLowerInvariant() || mt.Count(ch => ch == '/') != 1
                    || (p.AssetKinds.Count > 0 && !p.AssetKinds.Contains(mt[..mt.IndexOf('/')])))
                    errors.Add($"{who}: o parâmetro '{p.Name}' tem o tipo de arquivo inválido '{mt}'.");
            if (p.Min is { } lo && p.Max is { } hi && lo > hi) errors.Add($"{who}: o parâmetro '{p.Name}' tem mínimo maior que o máximo.");
        }
        foreach (var c in e.Constraints)
            foreach (var n in c.Parameters)
                if (!names.Contains(n)) errors.Add($"{who}: uma restrição cita o parâmetro inexistente '{n}'.");

        var caps = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in e.Capabilities)
        {
            if (!CloudIdRules.IsValid(c.CapabilityId)) errors.Add($"{who} tem código de capacidade inválido '{c.CapabilityId}'.");
            else if (!caps.Add(c.CapabilityId)) errors.Add($"{who} repete a capacidade '{c.CapabilityId}'.");
            if (c.Availability == CloudAvailability.Available && e.ValidatedAt is null)
                errors.Add($"{who} declara '{c.CapabilityId}' disponível sem estar validado.");
        }
    }

    /// <summary>Caminho relativo seguro: começa por uma barra, sem esquema, host, barras duplas, '..', barra invertida ou '?'.</summary>
    public static bool IsRelativePath(string? path) =>
        !string.IsNullOrEmpty(path) && path[0] == '/' && !path.StartsWith("//", StringComparison.Ordinal)
        && !path.Contains("..", StringComparison.Ordinal) && !path.Contains('\\') && !path.Contains("://", StringComparison.Ordinal)
        && !path.Contains('?') && !path.Contains('#') && path.All(c => c > ' ' && c < 127);

    private static HashSet<string> Ids(List<string> errors, string kind, IEnumerable<string> ids)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in ids)
        {
            if (!CloudIdRules.IsValid(id)) errors.Add($"Identificador de {kind} inválido: '{id}'.");
            else if (!set.Add(id)) errors.Add($"Identificador de {kind} repetido: '{id}'.");
        }
        return set;
    }

    private static void Https(List<string> errors, string who, params Uri?[] uris)
    {
        foreach (var u in uris)
            if (u is not null && !(u.IsAbsoluteUri && u.Scheme == Uri.UriSchemeHttps)) errors.Add($"Link de {who} precisa ser HTTPS absoluto.");
    }
}
