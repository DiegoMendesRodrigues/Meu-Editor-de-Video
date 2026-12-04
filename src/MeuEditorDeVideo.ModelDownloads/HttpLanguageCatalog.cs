// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using MeuEditorDeVideo.Core.Languages;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.ModelDownloads;

/// <summary>
/// Lê o índice dos pacotes de idioma (<c>https://&lt;site&gt;/languages/index.json</c>), só quando o usuário abre
/// "Instalar um novo idioma": HTTPS, só o host do site, sem redirecionamentos, sem cookies e sem enviar nenhum dado do usuário;
/// resposta limitada a 256 KB. O download de cada .zip é feito pelo <c>IModelDownloader</c>.
/// </summary>
public sealed class HttpLanguageCatalog : ILanguageCatalog, IDisposable
{
    private const int MaxBytes = 256 * 1024;
    private readonly HttpClient _http;
    private readonly ILogger<HttpLanguageCatalog>? _logger;

    public HttpLanguageCatalog(ILogger<HttpLanguageCatalog>? logger = null, HttpMessageHandler? handler = null)
    {
        _logger = logger;
        handler ??= new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            ConnectTimeout = TimeSpan.FromSeconds(15),
        };
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(25) };
        _http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MeuEditorDeVideo", "1.0"));
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default)
    {
        var url = LanguageEndpoints.IndexUrl;
        try
        {
            using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new IOException("O site ainda não publicou nenhum pacote de idioma.");
            if (response.StatusCode != HttpStatusCode.OK)
                throw new IOException($"O site respondeu {(int)response.StatusCode} ({response.ReasonPhrase}) ao listar os idiomas.");
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var buffer = new MemoryStream();
            var chunk = new byte[8192];
            int read;
            while ((read = await stream.ReadAsync(chunk, cancellationToken)) > 0)
            {
                buffer.Write(chunk, 0, read);
                if (buffer.Length > MaxBytes) throw new IOException("A lista de idiomas do site é grande demais.");
            }
            var packs = Parse(buffer.ToArray());
            _logger?.LogInformation("Idiomas disponíveis no site: {Count}.", packs.Count);
            return packs;
        }
        catch (Exception ex) when (ex is HttpRequestException or HttpIOException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new IOException($"Não foi possível consultar {url.Host}: {ex.Message} Verifique a conexão com a internet e tente de novo.", ex);
        }
    }

    /// <summary>
    /// Lê o índice: <c>{ "format": 1, "packs": [ { code, name, englishName, version, appVersion, file, size, sha256, coverage } ] }</c>.
    /// Entradas inválidas (código, arquivo, tamanho ou SHA-256 fora do padrão) são ignoradas; um formato de índice desconhecido é erro.
    /// </summary>
    public static IReadOnlyList<LanguagePackInfo> Parse(ReadOnlySpan<byte> json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json.ToArray());
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new IOException("A lista de idiomas do site não é um objeto JSON.");
            if (root.TryGetProperty("format", out var format) && format.ValueKind == JsonValueKind.Number && format.GetInt32() != LanguageEndpoints.Format)
                throw new IOException("A lista de idiomas do site usa um formato mais novo; atualize o Meu Editor de Vídeos.");
            var list = new List<LanguagePackInfo>();
            if (!root.TryGetProperty("packs", out var packs) || packs.ValueKind != JsonValueKind.Array) return list;
            foreach (var p in packs.EnumerateArray())
            {
                if (p.ValueKind != JsonValueKind.Object) continue;
                var code = Text(p, "code");
                var file = Text(p, "file");
                var sha = Text(p, "sha256");
                var name = Text(p, "name");
                var size = p.TryGetProperty("size", out var s) && s.ValueKind == JsonValueKind.Number ? s.GetInt64() : 0;
                if (!LanguageEndpoints.IsValidCode(code) || !LanguageEndpoints.IsValidFile(file) || string.IsNullOrWhiteSpace(name)) continue;
                if (sha is not { Length: 64 } || !sha.All(Uri.IsHexDigit) || size is <= 0 or > 64L << 20) continue;
                var coverage = p.TryGetProperty("coverage", out var c) && c.ValueKind == JsonValueKind.Number ? Math.Clamp(c.GetInt32(), 0, 100) : 0;
                list.Add(new LanguagePackInfo(code!, name.Trim(), Text(p, "englishName") ?? name.Trim(), Text(p, "version") ?? "1.0.0",
                    Text(p, "appVersion") ?? "", file!, size, sha.ToLowerInvariant(), coverage));
            }
            return list.OrderBy(l => l.EnglishName, StringComparer.CurrentCultureIgnoreCase).ToList();
        }
        catch (JsonException ex)
        {
            throw new IOException("A lista de idiomas do site não é um JSON válido.", ex);
        }
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public void Dispose() => _http.Dispose();
}
