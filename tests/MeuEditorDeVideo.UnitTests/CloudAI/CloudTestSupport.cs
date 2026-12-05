// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Requisição registrada pelo handler falso (cabeçalhos de credencial incluídos, para os testes conferirem o destino).</summary>
internal sealed record RecordedRequest(HttpMethod Method, Uri Uri, IReadOnlyDictionary<string, string> Headers, string? Body)
{
    public string? Header(string name) => Headers.TryGetValue(name, out var v) ? v : null;
}

/// <summary>HttpMessageHandler falso: nenhum teste desta pasta usa a rede nem chave real.</summary>
internal sealed class FakeHandler(Func<RecordedRequest, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    public List<RecordedRequest> Requests { get; } = [];

    public FakeHandler(Func<RecordedRequest, HttpResponseMessage> respond) : this((r, _) => Task.FromResult(respond(r))) { }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = request.Headers.ToDictionary(h => h.Key, h => string.Join(",", h.Value), StringComparer.OrdinalIgnoreCase);
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var recorded = new RecordedRequest(request.Method, request.RequestUri!, headers, body);
        Requests.Add(recorded);
        return await respond(recorded, cancellationToken);
    }

    public static HttpResponseMessage Json(int status, string body, TimeSpan? retryAfter = null)
    {
        var response = new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        if (retryAfter is { } r) response.Headers.RetryAfter = new RetryConditionHeaderValue(r);
        return response;
    }
}

/// <summary>Conteúdo que anuncia mais bytes do que entrega: simula download interrompido.</summary>
internal sealed class ShortContent(byte[] data, long declaredLength) : HttpContent
{
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => stream.WriteAsync(data).AsTask();

    protected override bool TryComputeLength(out long length)
    {
        length = declaredLength;
        return true;
    }
}

internal sealed class FakeSecrets(string? secret) : ISecretStore
{
    public bool IsAvailable => true;
    public void Save(SecretKey key, string value) => throw new NotSupportedException();
    public string? Get(SecretKey key) => secret;
    public bool Exists(SecretKey key) => secret is not null;
    public void Delete(SecretKey key) => throw new NotSupportedException();
}

internal sealed class TempPaths : IAppPaths, IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "med-nuvem-" + Guid.NewGuid().ToString("N"));

    public TempPaths() => Directory.CreateDirectory(Root);

    public string RoamingData => Path.Combine(Root, "roaming");
    public string LocalData => Path.Combine(Root, "local");
    public string Logs => Path.Combine(Root, "logs");
    public string Cache => Path.Combine(Root, "cache");
    public string Autosave => Path.Combine(Root, "autosave");
    public string AiModels => Path.Combine(Root, "models");
    public string Backups => Path.Combine(Root, "backups");
    public string SettingsFile => Path.Combine(Root, "settings.json");

    public void Dispose()
    {
        try { Directory.Delete(Root, recursive: true); } catch (IOException) { /* temporário */ }
    }
}

internal sealed class ListLogger : ILogger
{
    public List<string> Messages { get; } = [];
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
        Messages.Add(formatter(state, exception) + exception);
}
