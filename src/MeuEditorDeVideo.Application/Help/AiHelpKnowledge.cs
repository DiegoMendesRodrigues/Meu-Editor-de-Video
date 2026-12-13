// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Help;

namespace MeuEditorDeVideo.Application.Help;

/// <summary>
/// Conhecimento do assistente virtual sobre as IAs do editor, montado dos dados do próprio aplicativo: o catálogo da Central de IA
/// (provedores, fabricantes, modelos, o que cada um faz, preços e parâmetros) e o catálogo dos modelos locais. Gera seções para busca
/// (uma por provedor, por modelo, por tipo de tarefa, por IA local e visões gerais com comparações), nos idiomas do programa; os
/// rótulos são traduzidos, e os nomes e descrições vêm dos catálogos. Os números (preços) são os do catálogo em uso, com a data de
/// verificação: o assistente nunca inventa um valor que não esteja aqui.
/// </summary>
public sealed class AiHelpKnowledge(Func<CloudCatalog?> cloud, Func<IReadOnlyList<ModelCatalogEntry>> local) : IHelpExtraKnowledge
{
    private const int LineBase = -1000, ChunkSize = 12;

    public IReadOnlyList<HelpSection> Sections(string language)
    {
        var l = AiHelpLabels.For(language);
        var list = new List<HelpSection>();
        var line = LineBase;
        void Add(string chapter, string title, string text, string topic, double boost = 1) =>
            list.Add(new HelpSection(language, line--, 3, chapter, title, text.Trim(), topic, boost));

        var catalog = cloud();
        IReadOnlyList<ModelCatalogEntry> entries;
        try { entries = local(); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException) { entries = []; }
        var chapterCloud = l.ChapterCloud;
        var chapterLocal = l.ChapterLocal;

        Add(chapterLocal, l.OverviewTitle, Overview(l, catalog, entries), l.TopicCloud);
        Add(chapterLocal, l.CompareTitle, Compare(l), l.TopicCloud);

        if (entries.Count > 0)
        {
            Add(chapterLocal, l.LocalListTitle, LocalList(l, entries), l.TopicLocal);
            foreach (var e in entries) Add(chapterLocal, $"{l.LocalPrefix}: {e.Name}", LocalModel(l, e), l.TopicLocal);
        }
        if (catalog is null) return list;

        var manufacturers = catalog.Manufacturers.ToDictionary(m => m.Id);
        var providers = catalog.Providers.ToDictionary(p => p.Id);
        var models = catalog.Models.ToDictionary(m => m.Id);
        var endpoints = catalog.Endpoints.ToDictionary(e => e.Id);
        var profiles = catalog.PricingProfiles.ToDictionary(p => p.Id);
        var accesses = catalog.Accesses.Where(a => a.IsEnabled && models.ContainsKey(a.ModelId) && providers.ContainsKey(a.ProviderId)).ToList();

        IEnumerable<string> Caps(CloudModelAccess a) => a.EndpointIds.Where(endpoints.ContainsKey).SelectMany(id => endpoints[id].Capabilities)
            .Where(c => c.Availability is CloudAvailability.Available or CloudAvailability.UnderEvaluation).Select(c => c.CapabilityId).Distinct();
        string PriceLine(CloudModelAccess a) => a.PricingProfileId is { } pid && profiles.TryGetValue(pid, out var p) && p.Metrics.Count > 0
            ? string.Join("; ", p.Metrics.Select(m => $"{m.UnitPrice.ToString("0.####", CultureInfo.InvariantCulture)} {m.Currency} / {m.Unit}"))
            : l.NoPrice;
        string FirstPrice(CloudModelAccess a) => a.PricingProfileId is { } pid && profiles.TryGetValue(pid, out var p) && p.Metrics.Count > 0
            ? $"{p.Metrics[0].UnitPrice.ToString("0.####", CultureInfo.InvariantCulture)} {p.Metrics[0].Currency}/{p.Metrics[0].Unit}"
            : l.NoPrice;
        string CapNames(IEnumerable<string> ids) => string.Join(", ", ids.Select(c => l.Capability(c)));

        // Visão geral da Central de IA.
        var sb = new StringBuilder();
        sb.AppendLine(l.CloudIntro);
        sb.AppendLine($"{l.Providers}: {string.Join(", ", catalog.Providers.Select(p => p.Name))}.");
        sb.AppendLine($"{l.Manufacturers}: {string.Join(", ", catalog.Manufacturers.Select(m => m.Name))}.");
        sb.AppendLine($"{l.Models}: {catalog.Models.Count}; {l.Accesses}: {accesses.Count}.");
        sb.AppendLine($"{l.CatalogDate}: {catalog.UpdatedAt:yyyy-MM-dd} (v{catalog.Version}).");
        Add(chapterCloud, l.CloudOverviewTitle, sb.ToString(), l.TopicCloud);

        // Um provedor por seção: o que oferece e quanto cobra.
        foreach (var p in catalog.Providers)
        {
            var mine = accesses.Where(a => a.ProviderId == p.Id).OrderBy(a => models[a.ModelId].Name, StringComparer.OrdinalIgnoreCase).ToList();
            if (mine.Count == 0) continue;
            var t = new StringBuilder();
            t.AppendLine($"{l.Provider}: {p.Name}. {(p.RequiresApiBilling ? l.NeedsApi : l.NoApiBilling)}");
            if (p.DocumentationUrl is not null) t.AppendLine($"{l.Docs}: {p.DocumentationUrl}");
            if (p.PrivacyUrl is not null) t.AppendLine($"{l.Privacy}: {p.PrivacyUrl}");
            t.AppendLine($"{l.ModelsOffered} ({mine.Count}):");
            foreach (var a in mine)
                t.AppendLine($"- {models[a.ModelId].Name} ({manufacturers.GetValueOrDefault(models[a.ModelId].ManufacturerId)?.Name}): {CapNames(Caps(a))}. {l.Price}: {PriceLine(a)}.");
            Add(chapterCloud, $"{l.Provider}: {p.Name}", t.ToString(), l.TopicCloud);
        }

        // Um modelo por seção: fabricante, o que faz, onde usar e preço em cada provedor.
        foreach (var m in catalog.Models.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase))
        {
            var mine = accesses.Where(a => a.ModelId == m.Id).ToList();
            if (mine.Count == 0) continue;
            var t = new StringBuilder();
            t.AppendLine($"{l.Model}: {m.Name}{(m.Version is { } v && !m.Name.Contains(v) ? " " + v : "")} ({l.Manufacturer}: {manufacturers.GetValueOrDefault(m.ManufacturerId)?.Name ?? m.ManufacturerId}).");
            if (m.Categories.Count > 0) t.AppendLine($"{l.Categories}: {string.Join(", ", m.Categories)}.");
            if (!string.IsNullOrWhiteSpace(m.Description)) t.AppendLine(m.Description);
            t.AppendLine($"{l.WhatItDoes}: {CapNames(mine.SelectMany(Caps).Distinct())}.");
            t.AppendLine($"{l.WhereToUse}:");
            foreach (var a in mine)
            {
                var pars = a.EndpointIds.Where(endpoints.ContainsKey).SelectMany(id => endpoints[id].Parameters).Where(x => x.Required).Select(x => x.Name).Distinct().ToList();
                t.AppendLine($"- {providers[a.ProviderId].Name} ({l.Availability(a.Availability)}): {l.Price}: {PriceLine(a)}.{(pars.Count > 0 ? $" {l.RequiredFields}: {string.Join(", ", pars)}." : "")}");
            }
            Add(chapterCloud, $"{l.Model}: {m.Name}", t.ToString(), l.TopicCloud);
        }

        // Um tipo de tarefa por seção: os modelos que a fazem, lado a lado (base das comparações).
        var byCapability = accesses.SelectMany(a => Caps(a).Select(c => (Cap: c, Access: a))).GroupBy(x => x.Cap).OrderBy(g => g.Key);
        foreach (var g in byCapability)
        {
            var name = l.Capability(g.Key);
            // Uma linha por modelo, com o preço em cada provedor. Em blocos de 12 modelos: seções curtas, que a busca acha pelo nome da
            // tarefa sem que a lista longa perca para as curtas na pontuação.
            var perModel = g.GroupBy(x => x.Access.ModelId).OrderBy(x => models[x.Key].Name, StringComparer.OrdinalIgnoreCase).ToList();
            var blocks = (perModel.Count + ChunkSize - 1) / ChunkSize;
            for (var b = 0; b < blocks; b++)
            {
                var t = new StringBuilder();
                t.AppendLine($"{l.CompareModelsFor}: {name}. {name}.");
                foreach (var byModel in perModel.Skip(b * ChunkSize).Take(ChunkSize))
                    t.AppendLine($"- {models[byModel.Key].Name}: {string.Join(" / ", byModel.OrderBy(x => providers[x.Access.ProviderId].Name).Select(x => $"{providers[x.Access.ProviderId].Name} ({FirstPrice(x.Access)})"))}.");
                // A comparação da tarefa pesa mais que as seções de cada modelo (que repetem o nome da tarefa): a pergunta "qual modelo faz X" começa por ela.
                Add(chapterCloud, $"{l.CompareModelsFor}: {name}{(blocks > 1 ? $" ({b + 1}/{blocks})" : "")}", t.ToString(), l.TopicCloud, b == 0 ? 2.4 : 1.5);
            }
        }
        return list;
    }

    private static string Overview(AiHelpLabels l, CloudCatalog? catalog, IReadOnlyList<ModelCatalogEntry> entries)
    {
        var t = new StringBuilder();
        t.AppendLine(l.OverviewText);
        t.AppendLine($"{l.LocalAis}: {entries.Count}. {(catalog is null ? "" : $"{l.CloudModels}: {catalog.Models.Count} ({catalog.Providers.Count} {l.Providers.ToLowerInvariant()}).")}");
        return t.ToString();
    }

    private static string Compare(AiHelpLabels l) => l.CompareText;

    private static string LocalList(AiHelpLabels l, IReadOnlyList<ModelCatalogEntry> entries)
    {
        var t = new StringBuilder();
        t.AppendLine(l.LocalIntro);
        foreach (var e in entries.OrderBy(e => e.Capability).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            t.AppendLine($"- {e.Name}: {e.Purpose} ({FormatSize(e.TotalBytes)}, {e.License}).");
        return t.ToString();
    }

    private static string LocalModel(AiHelpLabels l, ModelCatalogEntry e)
    {
        var t = new StringBuilder();
        t.AppendLine($"{l.LocalPrefix}: {e.Name} ({e.Source}).");
        t.AppendLine(e.Purpose);
        if (e.Features.Count > 0) t.AppendLine($"{l.Enables}: {string.Join("; ", e.Features)}.");
        t.AppendLine($"{l.Download}: {FormatSize(e.TotalBytes)}; {l.Memory}: {e.MemoryMb} MB; {l.License}: {e.License}; {(e.Gpu ? l.GpuYes : l.GpuNo)}.");
        if (e.DependsOn.Count > 0) t.AppendLine($"{l.DependsOn}: {string.Join(", ", e.DependsOn)}.");
        t.AppendLine(l.LocalHow);
        return t.ToString();
    }

    private static string FormatSize(long bytes) => bytes >= 1L << 30 ? $"{bytes / (double)(1L << 30):0.#} GB" : bytes >= 1L << 20 ? $"{bytes / (double)(1L << 20):0.#} MB" : $"{bytes / 1024.0:0} KB";

    internal static readonly string[] CapabilityIds =
    [
        "audio-isolation", "avatar-generation", "background-removal", "image-to-image", "image-to-video", "lip-sync", "music-generation",
        "prompt-generation", "sound-effects", "speech-to-text", "text-generation", "text-to-image", "text-to-speech", "text-to-video",
        "upscale", "video-to-video", "video-translation", "voice-conversion",
    ];
}
