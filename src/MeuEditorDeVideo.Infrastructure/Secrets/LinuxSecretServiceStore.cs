// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Diagnostics;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Infrastructure.Secrets;

/// <summary>Resultado de uma execução de <c>secret-tool</c>.</summary>
public sealed record SecretToolResult(int ExitCode, string StandardOutput);

/// <summary>Executa o <c>secret-tool</c> (libsecret). Separado para ser testado sem um chaveiro de verdade.</summary>
public interface ISecretToolRunner
{
    /// <summary>O <c>secret-tool</c> existe e há sessão do D-Bus (condição mínima para o Secret Service responder).</summary>
    bool IsAvailable { get; }

    /// <summary>Roda com os argumentos (sem shell). O segredo, quando houver, vai pela entrada padrão, nunca pelos argumentos.</summary>
    SecretToolResult Run(IReadOnlyList<string> arguments, string? standardInput);
}

/// <summary>Executa o <c>secret-tool</c> do sistema como processo, sem shell e sem segredo na linha de comando.</summary>
public sealed class SecretToolProcessRunner(TimeSpan? timeout = null) : ISecretToolRunner
{
    private const string Tool = "secret-tool";
    private readonly TimeSpan _timeout = timeout ?? TimeSpan.FromSeconds(15);

    public bool IsAvailable =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DBUS_SESSION_BUS_ADDRESS")) && OnPath(Tool);

    public SecretToolResult Run(IReadOnlyList<string> arguments, string? standardInput)
    {
        var info = new ProcessStartInfo(Tool)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var a in arguments) info.ArgumentList.Add(a);
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Não foi possível iniciar o secret-tool.");
        // Saída e erro lidos em paralelo e o prazo vale desde o início: o secret-tool pode ficar esperando (por exemplo, um pedido
        // de desbloqueio do chaveiro), e ler até o fim antes de esperar deixaria a chamada presa sem limite.
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        try
        {
            if (standardInput is not null) process.StandardInput.Write(standardInput);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // o processo terminou antes de ler a entrada: o código de saída conta o que houve
        }
        if (!process.WaitForExit(_timeout))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("O secret-tool não respondeu.");
        }
        Task.WaitAll([output, errors], TimeSpan.FromSeconds(5));
        return new SecretToolResult(process.ExitCode, output.IsCompletedSuccessfully ? output.Result : "");
    }

    private static bool OnPath(string tool) =>
        (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Any(dir => File.Exists(Path.Combine(dir, tool)));
}

/// <summary>
/// Cofre do Linux: Secret Service (GNOME Keyring, KWallet e similares) pelo <c>secret-tool</c> (pacote libsecret-tools). Sem o
/// serviço, <see cref="IsAvailable"/> é falso e a nuvem fica indisponível: nunca se grava a chave em texto puro.
/// </summary>
public sealed class LinuxSecretServiceStore(ISecretToolRunner runner, string application = "MeuEditorDeVideo", Func<DateTime>? clock = null) : ISecretStore
{
    // A interface pergunta "há chave?" a cada atualização, para cada provedor; cada pergunta abre um processo. Guarda a resposta por
    // pouco tempo (e a descarta ao gravar ou apagar) para não abrir sete processos por atualização.
    private static readonly TimeSpan ExistsTtl = TimeSpan.FromSeconds(20);
    private readonly Dictionary<SecretKey, (bool Exists, DateTime At)> _exists = [];
    private readonly Func<DateTime> _now = clock ?? (() => DateTime.UtcNow);

    public bool IsAvailable => runner.IsAvailable;

    public void Save(SecretKey key, string secret)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        Require();
        string[] args = ["store", $"--label={application} ({key.ProviderId})", .. Attributes(key)];
        var result = runner.Run(args, secret);
        if (result.ExitCode != 0) throw new InvalidOperationException("Não foi possível gravar a chave no cofre do sistema (Secret Service).");
        lock (_exists) _exists.Remove(key);
    }

    public string? Get(SecretKey key)
    {
        Require();
        var result = runner.Run(["lookup", .. Attributes(key)], null);
        return result.ExitCode == 0 && result.StandardOutput.Length > 0 ? result.StandardOutput : null;
    }

    public bool Exists(SecretKey key)
    {
        lock (_exists)
            if (_exists.TryGetValue(key, out var cached) && _now() - cached.At < ExistsTtl) return cached.Exists;
        var exists = Get(key) is not null;
        lock (_exists) _exists[key] = (exists, _now());
        return exists;
    }

    public void Delete(SecretKey key)
    {
        Require();
        runner.Run(["clear", .. Attributes(key)], null);
        lock (_exists) _exists.Remove(key);
    }

    private string[] Attributes(SecretKey key) => ["app", application, "provider", key.ProviderId, "account", key.Account];

    private void Require()
    {
        if (!IsAvailable) throw new InvalidOperationException("O cofre do sistema (Secret Service) não está disponível.");
    }
}

/// <summary>Cofre ausente: tudo indisponível. A IA na nuvem não funciona, mas o editor e a IA local seguem normais.</summary>
public sealed class UnavailableSecretStore : ISecretStore
{
    public bool IsAvailable => false;

    public void Save(SecretKey key, string secret) =>
        throw new InvalidOperationException("O cofre do sistema não está disponível; a IA na nuvem não pode ser usada.");

    public string? Get(SecretKey key) => null;
    public bool Exists(SecretKey key) => false;
    public void Delete(SecretKey key) { }
}

/// <summary>Escolhe o cofre do sistema atual.</summary>
public static class SecretStoreFactory
{
    public static ISecretStore Create() =>
        OperatingSystem.IsWindows() ? new WindowsCredentialSecretStore()
        : OperatingSystem.IsLinux() ? new LinuxSecretServiceStore(new SecretToolProcessRunner())
        : new UnavailableSecretStore();
}
