// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Net.Http.Headers;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Http;

/// <summary>Limites e prazos de um cliente de provedor.</summary>
internal sealed record CloudHttpOptions
{
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(15);
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(60);
    public long MaxResponseBytes { get; init; } = 4 * 1024 * 1024;

    /// <summary>Teto de qualquer espera pedida por <c>Retry-After</c>.</summary>
    public TimeSpan MaxRetryAfter { get; init; } = TimeSpan.FromHours(1);
}

/// <summary>Resposta já lida (corpo limitado). Cabeçalhos de credencial nunca são guardados.</summary>
internal sealed record CloudHttpResponse(int Status, byte[] Body, TimeSpan? RetryAfter, string? RequestId, string? ContentType);

/// <summary>
/// Cliente HTTP de UM provedor. O host de destino é fixo (informado pelo adaptador, nunca pelo catálogo) e só HTTPS é usado.
/// Garante: caminho relativo seguro, sem redirecionamentos, sem cookies, timeouts, cancelamento, corpo limitado e logs sem
/// segredos. O token só é enviado nas requisições ao host fixo; downloads de resultado vão sem credencial.
/// </summary>
internal sealed class CloudHttpClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly CloudHttpOptions _options;
    private readonly ILogger? _logger;

    public CloudHttpClient(string host, CloudHttpOptions? options = null, HttpMessageHandler? handler = null, ILogger? logger = null)
    {
        if (!IsPlainHost(host)) throw new ArgumentException("Host inválido: informe só o nome do host.", nameof(host));
        Host = host;
        _options = options ?? new CloudHttpOptions();
        _logger = logger;
        handler ??= new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            UseProxy = true,
            ConnectTimeout = _options.ConnectTimeout,
        };
        _http = new HttpClient(handler, disposeHandler: true) { Timeout = Timeout.InfiniteTimeSpan };
        _http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MeuEditorDeVideo", "1.0"));
    }

    public string Host { get; }

    public static bool IsPlainHost(string? host) =>
        !string.IsNullOrEmpty(host) && host.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-') && host.Contains('.', StringComparison.Ordinal);

    /// <summary>Caminho e consulta seguros: caminho relativo válido e consulta sem espaços nem quebras.</summary>
    private Uri BuildUri(string path, string? query)
    {
        if (!CloudCatalogValidator.IsRelativePath(path))
            throw new CloudProviderException(CloudErrorCodes.InvalidPath, "Caminho recusado: o destino precisa ser um caminho relativo ao host fixo do provedor.");
        if (query is not null && (query.Length > 512 || query.Any(c => c <= ' ' || c >= 127 || c == '#')))
            throw new CloudProviderException(CloudErrorCodes.InvalidPath, "Consulta recusada: caracteres inválidos.");
        return new UriBuilder(Uri.UriSchemeHttps, Host) { Path = path, Query = query ?? "" }.Uri;
    }

    public async Task<CloudHttpResponse> SendAsync(HttpMethod method, string path, string? query, HttpContent? content,
        IReadOnlyDictionary<string, string>? headers, string? secret, CancellationToken cancellationToken)
    {
        var uri = BuildUri(path, query);
        using var request = new HttpRequestMessage(method, uri) { Content = content };
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (headers is not null)
            foreach (var (name, value) in headers) request.Headers.TryAddWithoutValidation(name, value);
        // Corpo grande (imagem em Base64): pede ao servidor que diga antes de receber o corpo se aceita o pedido. Uma recusa chega como
        // resposta (com o status) em vez de uma conexão derrubada no meio do envio; servidor sem suporte só atrasa o envio em 1 s.
        if (content?.Headers.ContentLength > 256 * 1024) request.Headers.ExpectContinue = true;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_options.RequestTimeout);
        try
        {
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            var retryAfter = ParseRetryAfter(response.Headers.RetryAfter);
            var requestId = response.Headers.TryGetValues("request-id", out var ids) ? ids.FirstOrDefault() : null;
            if (status is >= 300 and < 400)
            {
                _logger?.LogWarning("Redirecionamento recusado de {Host} ({Status}).", Host, status);
                throw new CloudProviderException(CloudErrorCodes.RedirectRefused, "O provedor tentou redirecionar a requisição; recusado por segurança.", httpStatus: status);
            }
            var body = await ReadLimitedAsync(response, _options.MaxResponseBytes, timeout.Token).ConfigureAwait(false);
            _logger?.LogDebug("{Method} {Host}{Path} -> {Status} ({Bytes} bytes, request-id {RequestId}).", method, Host, path, status, body.Length,
                CloudRedaction.Snippet(requestId, 64, secret));
            return new CloudHttpResponse(status, body, retryAfter, requestId, response.Content.Headers.ContentType?.MediaType);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new CloudProviderException(CloudErrorCodes.Timeout, "O provedor não respondeu a tempo.", ambiguous: true);
        }
        catch (Exception ex) when (ex is HttpRequestException or HttpIOException or IOException)
        {
            // Diagnóstico sem segredos: host, caminho, tipo da exceção (e da interna) e o tamanho do corpo enviado; a chave vai só no cabeçalho.
            _logger?.LogWarning("Falha de conexão em {Method} {Host}{Path}: {Tipo} / {Interna} (corpo de {Bytes} bytes). {Mensagem}", method, Host, path,
                ex.GetType().Name, ex.InnerException?.GetType().Name ?? "-", content?.Headers.ContentLength ?? 0,
                CloudRedaction.Snippet(ex.Message + " | " + ex.InnerException?.Message, 300, secret));
            throw new CloudProviderException(CloudErrorCodes.Network, "Falha de conexão com o provedor: " + CloudRedaction.Snippet(ex.Message, 160, secret), ambiguous: true, inner: ex);
        }
    }

    /// <summary>Host permitido: igual a um item da lista ou, para um item "*.dominio", qualquer subdomínio dele (nunca o próprio domínio nem um nome que só termine igual, como "xdominio").</summary>
    public static bool HostAllowed(IReadOnlySet<string> allowedHosts, string host)
    {
        if (allowedHosts.Contains(host)) return true;
        foreach (var item in allowedHosts)
            if (item.StartsWith("*.", StringComparison.Ordinal) && host.Length > item.Length - 1 && host.EndsWith(item.AsSpan(1), StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    /// <summary>
    /// Baixa um resultado para um arquivo. Só HTTPS e só hosts da lista fixa do adaptador; sem credencial; limite de tamanho;
    /// o arquivo só passa a existir com o nome final quando o corpo veio inteiro (conferido pelo Content-Length, quando houver).
    /// </summary>
    public static async Task<long> DownloadAsync(HttpMessageHandler? handler, Uri url, IReadOnlySet<string> allowedHosts, string destinationFile,
        long maxBytes, CloudHttpOptions options, CancellationToken cancellationToken)
    {
        if (url.Scheme != Uri.UriSchemeHttps || !HostAllowed(allowedHosts, url.Host) || !url.IsDefaultPort)
            throw new CloudProviderException(CloudErrorCodes.HostNotAllowed, "O endereço do resultado não está entre os hosts permitidos do provedor.");
        using var http = new HttpClient(handler ?? new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false, ConnectTimeout = options.ConnectTimeout },
            disposeHandler: handler is null) { Timeout = Timeout.InfiniteTimeSpan };
        var partial = destinationFile + ".parcial";
        try
        {
            // Prazo de inatividade, não total: vídeos grandes podem demorar, mas o fluxo não pode travar.
            using var idle = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            idle.CancelAfter(options.RequestTimeout);
            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, idle.Token).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            if (status is >= 300 and < 400) throw new CloudProviderException(CloudErrorCodes.RedirectRefused, "Redirecionamento recusado no download.", httpStatus: status);
            if (status != 200) throw new CloudProviderException(CloudErrorCodes.FromStatus(status), $"O download do resultado respondeu {status}.", httpStatus: status);
            var expected = response.Content.Headers.ContentLength;
            if (expected > maxBytes) throw new CloudProviderException(CloudErrorCodes.ResponseTooLarge, "O resultado é maior que o limite permitido.");
            long total = 0;
            await using (var input = await response.Content.ReadAsStreamAsync(idle.Token).ConfigureAwait(false))
            await using (var output = new FileStream(partial, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                var buffer = new byte[81920];
                int read;
                while ((read = await input.ReadAsync(buffer, idle.Token).ConfigureAwait(false)) > 0)
                {
                    total += read;
                    if (total > maxBytes) throw new CloudProviderException(CloudErrorCodes.ResponseTooLarge, "O resultado passou do limite permitido durante o download.");
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                    idle.CancelAfter(options.RequestTimeout);
                }
            }
            if (expected is { } e && total != e)
                throw new CloudProviderException(CloudErrorCodes.PartialDownload, "O download terminou antes do fim do arquivo.", ambiguous: false);
            if (total == 0) throw new CloudProviderException(CloudErrorCodes.PartialDownload, "O resultado veio vazio.");
            File.Move(partial, destinationFile, overwrite: true);
            return total;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new CloudProviderException(CloudErrorCodes.Timeout, "O download do resultado ficou parado e foi interrompido.");
        }
        catch (Exception ex) when (ex is HttpRequestException or HttpIOException or IOException)
        {
            throw new CloudProviderException(CloudErrorCodes.PartialDownload, "O download do resultado foi interrompido.", inner: ex);
        }
        finally
        {
            try { File.Delete(partial); } catch (IOException) { /* sobra inofensiva */ }
        }
    }

    private static async Task<byte[]> ReadLimitedAsync(HttpResponseMessage response, long max, CancellationToken ct)
    {
        if (response.Content.Headers.ContentLength > max)
            throw new CloudProviderException(CloudErrorCodes.ResponseTooLarge, "A resposta do provedor é maior que o limite permitido.");
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        while ((read = await stream.ReadAsync(chunk, ct).ConfigureAwait(false)) > 0)
        {
            buffer.Write(chunk, 0, read);
            if (buffer.Length > max) throw new CloudProviderException(CloudErrorCodes.ResponseTooLarge, "A resposta do provedor passou do limite permitido.");
        }
        return buffer.ToArray();
    }

    private TimeSpan? ParseRetryAfter(RetryConditionHeaderValue? header)
    {
        TimeSpan? value = header?.Delta ?? (header?.Date is { } d ? d - DateTimeOffset.UtcNow : null);
        if (value is null) return null;
        if (value < TimeSpan.Zero) value = TimeSpan.Zero;
        return value > _options.MaxRetryAfter ? _options.MaxRetryAfter : value;
    }

    public void Dispose() => _http.Dispose();
}
