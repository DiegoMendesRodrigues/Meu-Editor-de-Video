// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;

namespace MeuEditorDeVideo.Core.AI.Cloud;

/// <summary>
/// Valida os valores de um formulário contra os parâmetros e restrições de um <see cref="CloudEndpoint"/>. Valores são
/// texto neutro de cultura (números com ponto decimal; booleanos <c>true</c>/<c>false</c>; arquivos pelo id do asset).
/// Parâmetros que o endpoint não declara são recusados: o usuário não vê nem envia opções incompatíveis.
/// </summary>
public static class CloudEndpointValidator
{
    /// <summary>Lista os problemas; vazia = os valores atendem ao endpoint.</summary>
    public static IReadOnlyList<string> Validate(CloudEndpoint endpoint, IReadOnlyDictionary<string, string> values)
    {
        var errors = new List<string>();
        var declared = endpoint.Parameters.ToDictionary(p => p.Name, StringComparer.Ordinal);

        foreach (var name in values.Keys)
            if (!declared.ContainsKey(name)) errors.Add($"O parâmetro '{name}' não existe neste endpoint.");

        foreach (var p in endpoint.Parameters)
        {
            var present = values.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw);
            if (!present)
            {
                if (p.Required && p.Default is null) errors.Add($"O parâmetro '{p.Name}' é obrigatório.");
                continue;
            }
            CheckValue(errors, p, raw!);
        }

        foreach (var c in endpoint.Constraints)
        {
            var given = c.Parameters.Count(n => Given(values, n));
            var failed = c.Kind switch
            {
                CloudConstraintKind.MutuallyExclusive => given > 1,
                CloudConstraintKind.RequiresTogether => given > 0 && given < c.Parameters.Count,
                CloudConstraintKind.RequiresAny => given == 0,
                _ => false,
            };
            if (failed) errors.Add(c.Message ?? $"Combinação inválida de parâmetros: {string.Join(", ", c.Parameters)}.");
        }
        return errors;
    }

    private static bool Given(IReadOnlyDictionary<string, string> values, string name) =>
        values.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v);

    private static void CheckValue(List<string> errors, CloudEndpointParameter p, string raw)
    {
        switch (p.Type)
        {
            case CloudParameterType.Text:
                if (p.MaxLength is { } max && raw.Length > max) errors.Add($"'{p.Name}' passa de {max} caracteres.");
                break;
            case CloudParameterType.Integer:
                if (!long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)) errors.Add($"'{p.Name}' precisa ser um número inteiro.");
                else Range(errors, p, i);
                break;
            case CloudParameterType.Number:
                if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var d)) errors.Add($"'{p.Name}' precisa ser um número.");
                else Range(errors, p, d);
                break;
            case CloudParameterType.Boolean:
                if (raw is not ("true" or "false")) errors.Add($"'{p.Name}' precisa ser true ou false.");
                break;
            case CloudParameterType.Choice:
                if (!p.Choices.Contains(raw, StringComparer.Ordinal)) errors.Add($"'{p.Name}' não aceita o valor '{raw}'.");
                break;
            case CloudParameterType.Asset:
                // O tipo e o conteúdo do arquivo são conferidos na hora do envio, com o consentimento; aqui só a quantidade.
                var count = raw.Split((char)10, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;
                if (count > Math.Max(1, p.MaxItems)) errors.Add($"'{p.Name}' aceita no máximo {Math.Max(1, p.MaxItems)} arquivo(s).");
                break;
        }
    }

    private static void Range(List<string> errors, CloudEndpointParameter p, decimal v)
    {
        if (p.Min is { } lo && v < lo) errors.Add($"'{p.Name}' não pode ser menor que {lo.ToString(CultureInfo.InvariantCulture)}.");
        if (p.Max is { } hi && v > hi) errors.Add($"'{p.Name}' não pode ser maior que {hi.ToString(CultureInfo.InvariantCulture)}.");
    }
}
