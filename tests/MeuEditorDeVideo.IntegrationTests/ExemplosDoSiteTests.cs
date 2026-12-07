// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using System.Text;
using System.Text.Json;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.CloudAIEngine;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Infrastructure.Secrets;
using MeuEditorDeVideo.IntegrationTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.IntegrationTests;

/// <summary>
/// Gera os exemplos de IA remota que o site mostra (um vídeo e uma imagem), pelo mesmo serviço da Central de IA do aplicativo, com
/// as chaves reais do cofre do sistema (só leitura) e todo o resto numa pasta temporária: não mexe nos dados do aplicativo.
/// Não roda sem variáveis de ambiente, para nunca gastar dinheiro sem querer:
/// <list type="bullet">
/// <item><c>MED_EXEMPLOS_SITE=&lt;pasta de saída&gt;</c> lista, sem rede, os acessos dos modelos com chave, parâmetros e custo estimado
/// (arquivo <c>acessos.txt</c> na pasta de saída; nunca escreve chaves).</item>
/// <item><c>MED_EXEMPLOS_ENVIAR=&lt;arquivo .json&gt;</c> (além da anterior) envia UMA tarefa, com provedor, endpoint, valores e nome de saída do
/// arquivo, espera terminar e copia o resultado para a pasta de saída. Cobra do provedor.</item>
/// </list>
/// </summary>
public sealed class ExemplosDoSiteTests
{
    private static readonly string[] Modelos = ["seedance-2-0-mini", "nano-banana-2"];

    private sealed record Tarefa(string Provider, string Endpoint, Dictionary<string, string> Values, string Saida, string Finalidade);

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static (AppContainer App, CentralDeIaServico Service, ResultLibrary Library, ISecretStore Secrets) Montar()
    {
        var app = new AppContainer(TempFiles.NewRoot("exemplos-site"));
        var secrets = new WindowsCredentialSecretStore();
        var catalog = new CloudCatalogService(app.Paths);
        var registry = new CloudProviderRegistry(
        [
            new KieAiProvider(secrets, catalog), new FalAiProvider(secrets, catalog), new RunwareProvider(secrets, catalog),
            new WaveSpeedProvider(secrets, catalog), new ElevenLabsProvider(secrets), new OpenAiProvider(secrets),
            new AnthropicProvider(secrets),
        ]);
        var fonte = new CentralDeIaFonteReal(catalog, registry);
        var library = new ResultLibrary(() => Path.Combine(app.Root, "biblioteca"));
        var dialogs = DispatchProxy.Create<IDialogService, ConsentirInterceptor>();
        var service = new CentralDeIaServico(
            fonte, app.Get<ISettingsService>(), dialogs, secrets, app.Get<ICloudUsageStore>(), app.Get<ICloudJobStore>(), clock: null,
            importer: null, timeline: null, resultsRoot: Path.Combine(app.Paths.LocalData, "nuvem", "resultados"), pollInterval: TimeSpan.FromSeconds(5),
            projects: null, library: library, thumbnails: null);
        return (app, service, library, secrets);
    }

    [Fact]
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public async Task Lista_e_envia_os_exemplos_de_IA_remota_do_site()
    {
        var saida = Environment.GetEnvironmentVariable("MED_EXEMPLOS_SITE");
        if (string.IsNullOrWhiteSpace(saida) || !OperatingSystem.IsWindows()) return;
        Directory.CreateDirectory(saida);
        var (app, service, library, _) = Montar();
        using (app)
        {
            // 1) acessos com chave, parâmetros e custo estimado (sem rede)
            var sb = new StringBuilder();
            foreach (var modelo in Modelos)
            {
                foreach (var info in service.Accesses.Where(a => a.Model.Id == modelo))
                {
                    sb.AppendLine($"== {info.Model.Name} | provedor={info.Provider.Id} | chave={(service.HasKey(info.Provider.Id) ? "sim" : "não")} | adaptador={(service.HasAdapter(info.Provider.Id) ? "sim" : "não")} | usável={info.IsUsable} | disponibilidade={info.Access.Availability}");
                    sb.AppendLine($"   endpoint={info.Endpoint?.Id} | provedor-modelo={info.Access.ProviderModelId}");
                    foreach (var m in info.Metrics) sb.AppendLine($"   preço: {m.MetricId} {m.UnitPrice} {m.Currency}/{m.Unit} {m.Conditions}");
                    if (info.Endpoint is { } e)
                        foreach (var p in e.Parameters)
                            sb.AppendLine($"   param: {p.Name} tipo={p.Type} obrig={p.Required} min={p.Min} max={p.Max} escolhas=[{string.Join(",", p.Choices)}]");
                }
            }
            File.WriteAllText(Path.Combine(saida, "acessos.txt"), sb.ToString(), Encoding.UTF8);

            // 2) envio de uma tarefa (cobra do provedor), só com o arquivo de pedido
            var arquivo = Environment.GetEnvironmentVariable("MED_EXEMPLOS_ENVIAR");
            if (string.IsNullOrWhiteSpace(arquivo)) return;
            var tarefa = JsonSerializer.Deserialize<Tarefa>(File.ReadAllText(arquivo), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            library.EnsureFolders(service.Catalog.Providers.Select(p => p.Name));
            await service.SetCloudEnabledAsync(true);
            await service.SetProviderEnabledAsync(tarefa.Provider, true);
            await service.UpdateAsync(c => c with { BlockWhenPriceUnknown = false, MonthlyLimit = 50m, BudgetCurrency = "USD" });
            var info2 = service.Accesses.First(a => a.Provider.Id == tarefa.Provider && a.Endpoint?.Id == tarefa.Endpoint);
            var resposta = await service.SendAsync(info2, tarefa.Values, tarefa.Finalidade);
            File.AppendAllText(Path.Combine(saida, "envio.log"), $"{DateTimeOffset.Now:O} {tarefa.Saida}: {resposta.Resultado} - {resposta.Mensagem}{CentralDeIaTexto.ReasonSuffix(resposta.Job)}{Environment.NewLine}");
            Assert.True(resposta.Enviado, resposta.Mensagem);

            var limite = DateTimeOffset.Now.AddMinutes(25);
            while (DateTimeOffset.Now < limite)
            {
                await service.RefreshJobsAsync();
                var job = service.Jobs.FirstOrDefault(j => j.Id == resposta.Job!.Id);
                if (job is { Status: AiJobStatus.Failed or AiJobStatus.Cancelled })
                    throw new InvalidOperationException($"Tarefa terminou como {job.Status}: {job.SafeErrorCode} {job.ProviderMessage}");
                if (library.Entries().Any(e => e.JobId == resposta.Job!.Id)) break;
                await Task.Delay(TimeSpan.FromSeconds(8));
            }
            var entrada = library.Entries().FirstOrDefault(e => e.JobId == resposta.Job!.Id)
                ?? throw new TimeoutException("A tarefa não terminou no tempo esperado.");
            File.Copy(library.FullPath(entrada), Path.Combine(saida, tarefa.Saida + Path.GetExtension(library.FullPath(entrada))), overwrite: true);
            var custo = service.Jobs.First(j => j.Id == resposta.Job!.Id);
            File.AppendAllText(Path.Combine(saida, "envio.log"), $"{DateTimeOffset.Now:O} {tarefa.Saida}: concluída, custo estimado {custo.EstimatedCost} {custo.Currency}, real {custo.ActualCost}{Environment.NewLine}");
        }
    }

    public class ConsentirInterceptor : DispatchProxy
    {
        // A pessoa autorizou, no chat, estes envios exatos (modelo, texto e custo mostrados no registro).
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod!.Name == nameof(IDialogService.AskAiConsent))
                return new ConsentDecision(true, DateTimeOffset.UtcNow, CentralDeIaServico.Fingerprint((AiDataDisclosure)args![0]!));
            var type = targetMethod.ReturnType;
            return type == typeof(void) || !type.IsValueType ? null : Activator.CreateInstance(type);
        }
    }
}
