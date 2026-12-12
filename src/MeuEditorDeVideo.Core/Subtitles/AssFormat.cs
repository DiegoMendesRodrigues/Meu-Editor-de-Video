// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Core.Subtitles;

/// <summary>
/// Leitura e escrita de legendas ASS/SSA (SubStation Alpha). Só tempo e texto entram: estilo, posição e efeitos de cada linha são ignorados.
/// Os textos deste arquivo são o formato do arquivo, não texto da interface (o extrator de traduções o ignora).
/// </summary>
internal static class AssFormat
{
    private const long TicksPerMillisecond = MediaTime.TicksPerSecond / 1000;

    private static readonly Regex AssOverrideRegex = new(@"\{\\[^}]*\}", RegexOptions.CultureInvariant);

    /// <summary>O conteúdo começa pelo cabeçalho de um arquivo ASS/SSA.</summary>
    internal static bool LooksLikeAss(string text) => text.TrimStart().StartsWith("[Script Info]", StringComparison.OrdinalIgnoreCase);

    /// <summary>Lê as linhas "Dialogue:" da seção [Events]; null se o arquivo não tem a seção.</summary>
    internal static IReadOnlyList<SubtitleCue>? Parse(string text)
    {
        var inEvents = false;
        string[]? fields = null;
        var cues = new List<SubtitleCue>();
        var sawEvents = false;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith('['))
            {
                inEvents = line.Equals("[Events]", StringComparison.OrdinalIgnoreCase);
                sawEvents |= inEvents;
                continue;
            }
            if (!inEvents) continue;
            if (line.StartsWith("Format:", StringComparison.OrdinalIgnoreCase))
            {
                fields = line["Format:".Length..].Split(',').Select(f => f.Trim().ToLowerInvariant()).ToArray();
                continue;
            }
            if (!line.StartsWith("Dialogue:", StringComparison.OrdinalIgnoreCase)) continue;

            // Formato padrão de SSA/ASS quando a seção não traz "Format:".
            fields ??= ["layer", "start", "end", "style", "name", "marginl", "marginr", "marginv", "effect", "text"];
            var textIndex = Array.IndexOf(fields, "text");
            var startIndex = Array.IndexOf(fields, "start");
            var endIndex = Array.IndexOf(fields, "end");
            if (textIndex < 0 || startIndex < 0 || endIndex < 0) continue;

            // O texto é o último campo e pode conter vírgulas.
            var parts = line["Dialogue:".Length..].TrimStart().Split(',', fields.Length);
            if (parts.Length < fields.Length) continue;
            if (!TryAssTime(parts[startIndex], out var start) || !TryAssTime(parts[endIndex], out var end) || end <= start) continue;
            var body = CleanAssText(parts[textIndex]);
            if (body.Length == 0) continue;
            cues.Add(new SubtitleCue(start, end, body));
        }

        if (!sawEvents) return null;
        return cues.OrderBy(c => c.Start).ToList();
    }

    private static bool TryAssTime(string value, out MediaTime time)
    {
        // H:MM:SS.cc (centésimos); aceita 1 a 3 casas decimais.
        var match = Regex.Match(value.Trim(), @"^(\d{1,2}):(\d{2}):(\d{2})[.,](\d{1,3})$", RegexOptions.CultureInvariant);
        if (!match.Success) { time = MediaTime.Zero; return false; }
        var h = long.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var m = long.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        var sec = long.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
        var fraction = match.Groups[4].Value;
        var ms = long.Parse(fraction.PadRight(3, '0'), CultureInfo.InvariantCulture);
        time = new MediaTime((((h * 60 + m) * 60 + sec) * 1000 + ms) * TicksPerMillisecond);
        return true;
    }

    private static string CleanAssText(string value)
    {
        var s = AssOverrideRegex.Replace(value, string.Empty)
            .Replace("\\N", "\n", StringComparison.Ordinal)
            .Replace("\\n", "\n", StringComparison.Ordinal)
            .Replace("\\h", " ", StringComparison.Ordinal);
        var lines = s.Split('\n').Select(l => l.TrimEnd()).Where(l => l.Length > 0);
        return string.Join('\n', lines);
    }

    internal static string Write(IEnumerable<SubtitleCue> cues)
    {
        var sb = new StringBuilder();
        sb.Append("[Script Info]\nScriptType: v4.00+\nWrapStyle: 0\nScaledBorderAndShadow: yes\n\n");
        sb.Append("[V4+ Styles]\nFormat: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding\n");
        sb.Append("Style: Default,Arial,48,&H00FFFFFF,&H000000FF,&H00000000,&H64000000,0,0,0,0,100,100,0,0,1,2,1,2,20,20,30,1\n\n");
        sb.Append("[Events]\nFormat: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text\n");
        foreach (var cue in cues)
        {
            var start = MediaTime.Max(cue.Start, MediaTime.Zero);
            var end = MediaTime.Max(cue.End, MediaTime.Zero);
            if (end <= start) continue;
            var lines = (cue.Text ?? string.Empty).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n')
                .Split('\n').Select(l => l.TrimEnd()).Where(l => l.Length > 0).ToList();
            if (lines.Count == 0) continue;
            // Chaves abririam um bloco de efeitos: viram parênteses.
            var body = string.Join("\\N", lines).Replace('{', '(').Replace('}', ')');
            sb.Append("Dialogue: 0,").Append(FormatAssTime(start)).Append(',').Append(FormatAssTime(end)).Append(",Default,,0,0,0,,").Append(body).Append('\n');
        }
        return sb.ToString();
    }

    private static string FormatAssTime(MediaTime time)
    {
        var cs = (long)Math.Round(time.Ticks / (double)(TicksPerMillisecond * 10));
        var hours = cs / 360_000;
        var minutes = cs / 6000 % 60;
        var seconds = cs / 100 % 60;
        var centis = cs % 100;
        return FormattableString.Invariant($"{hours}:{minutes:00}:{seconds:00}.{centis:00}");
    }
}
