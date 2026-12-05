// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Infrastructure.Secrets;

namespace MeuEditorDeVideo.IntegrationTests;

/// <summary>
/// O cofre do Linux de verdade: <c>secret-tool</c> falando com um Secret Service (gnome-keyring) numa sessão do D-Bus. No CI o
/// passo "Testar o cofre do sistema (Linux)" sobe o chaveiro destravado e define <c>MED_REQUIRE_SECRET_SERVICE=1</c>; fora dele
/// (e em máquinas sem chaveiro) os testes são ignorados, para nunca mexer no chaveiro de quem desenvolve.
/// </summary>
public sealed class SecretServiceRealTests
{
    private static bool Required => Environment.GetEnvironmentVariable("MED_REQUIRE_SECRET_SERVICE") is "1" or "true";

    private static string? SkipReason() =>
        !OperatingSystem.IsLinux() ? "Só no Linux."
        : Required ? null
        : "Defina MED_REQUIRE_SECRET_SERVICE=1 dentro de uma sessão do D-Bus com chaveiro destravado (veja o CI).";

    public sealed class RealFactAttribute : FactAttribute
    {
        public RealFactAttribute() => Skip = SkipReason();
    }

    [RealFact]
    public void Grava_le_confere_e_apaga_no_Secret_Service_de_verdade()
    {
        var runner = new SecretToolProcessRunner();
        Assert.True(runner.IsAvailable, "secret-tool e DBUS_SESSION_BUS_ADDRESS são necessários neste teste.");
        // aplicativo de teste próprio: nunca toca nas chaves reais do editor
        var store = new LinuxSecretServiceStore(runner, application: "MeuEditorDeVideo.Teste." + Guid.NewGuid().ToString("N"));
        var key = new SecretKey("provedor-de-teste", "conta-de-teste");
        const string secret = "sk-teste-com-espaço e acentuação ção/+=";
        try
        {
            Assert.False(store.Exists(key));
            Assert.Null(store.Get(key));

            store.Save(key, secret);
            Assert.True(store.Exists(key));
            Assert.Equal(secret, store.Get(key));

            // regravar troca o valor, não duplica
            store.Save(key, secret + "-2");
            Assert.Equal(secret + "-2", store.Get(key));

            // outra conta do mesmo provedor é independente
            Assert.Null(store.Get(new SecretKey("provedor-de-teste", "outra")));
        }
        finally
        {
            store.Delete(key);
        }
        Assert.False(store.Exists(key));
        Assert.Null(store.Get(key));
    }

    [RealFact]
    public void O_segredo_nao_aparece_nos_argumentos_do_processo()
    {
        // O segredo vai pela entrada padrão. Aqui confere-se, no que o executor monta, que nenhum argumento o contém.
        var seen = new List<string>();
        var spy = new SpyRunner(new SecretToolProcessRunner(), seen);
        var store = new LinuxSecretServiceStore(spy, application: "MeuEditorDeVideo.Teste." + Guid.NewGuid().ToString("N"));
        var key = new SecretKey("provedor-de-teste");
        try
        {
            store.Save(key, "segredo-que-nao-pode-vazar");
        }
        finally
        {
            store.Delete(key);
        }
        Assert.NotEmpty(seen);
        Assert.DoesNotContain(seen, a => a.Contains("segredo-que-nao-pode-vazar", StringComparison.Ordinal));
    }

    [Fact]
    public void O_executor_aplica_o_prazo_mesmo_quando_o_processo_nao_responde()
    {
        // Um "secret-tool" falso que dorme: antes, a leitura da saída até o fim vinha antes do prazo e a chamada ficava presa.
        if (!OperatingSystem.IsLinux()) return;
        var dir = Path.Combine(Path.GetTempPath(), "med-secret-lento-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var oldPath = Environment.GetEnvironmentVariable("PATH");
        try
        {
            var script = Path.Combine(dir, "secret-tool");
            File.WriteAllText(script, "#!/bin/sh\nsleep 30\n");
            File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            Environment.SetEnvironmentVariable("PATH", dir + Path.PathSeparator + oldPath);

            var runner = new SecretToolProcessRunner(TimeSpan.FromMilliseconds(800));
            var started = DateTime.UtcNow;
            Assert.Throws<TimeoutException>(() => runner.Run(["lookup", "app", "x"], null));
            Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(10), "o prazo não foi respeitado");
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", oldPath);
            try { Directory.Delete(dir, true); } catch (IOException) { }
        }
    }

    private sealed class SpyRunner(ISecretToolRunner inner, List<string> seen) : ISecretToolRunner
    {
        public bool IsAvailable => inner.IsAvailable;

        public SecretToolResult Run(IReadOnlyList<string> arguments, string? standardInput)
        {
            seen.AddRange(arguments);
            return inner.Run(arguments, standardInput);
        }
    }
}
