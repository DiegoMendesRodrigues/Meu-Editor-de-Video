// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Infrastructure.Cloud;
using MeuEditorDeVideo.Infrastructure.Paths;

namespace MeuEditorDeVideo.UnitTests.AI;

public class CloudJobsTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 5, 12, 0, 0, TimeSpan.Zero);

    private sealed class FakeSettings(CloudAiSettings cloud) : ISettingsService
    {
        public AppSettings Current { get; private set; } = new() { CloudAi = cloud };
        public event EventHandler<AppSettings>? Changed { add { } remove { } }
        public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default) { Current = settings; return Task.CompletedTask; }
    }

    private sealed class FakeProvider : ICloudAiProvider, ICloudRemoteFileCleanup
    {
        public List<string> Deleted = [];
        public bool CleanupUnavailable;
        public Task DeleteRemoteFilesAsync(IReadOnlyList<string> remoteFileIds, CancellationToken ct)
        {
            if (CleanupUnavailable) throw new CloudCallFailedException("network-error", "sem conexão", ambiguous: false, null, retryable: true);
            Deleted.AddRange(remoteFileIds);
            return Task.CompletedTask;
        }

        public Func<AiJobRequest, ProviderSubmitResult> OnSubmit = _ => new ProviderSubmitResult(true, "tarefa-1");
        public Queue<Func<ProviderJobSnapshot>> Snapshots = [];
        public Func<ProviderCancelResult> OnCancel = () => new ProviderCancelResult(true);
        public int SubmitCalls;
        public int GetCalls;
        public string ProviderId => "prov-1";
        public string Host => "api.exemplo.test";
        public Task<ProviderConnection> ValidateConnectionAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken ct) { SubmitCalls++; return Task.FromResult(OnSubmit(request)); }
        public Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken ct)
        {
            GetCalls++;
            return Task.FromResult(Snapshots.Count > 0 ? Snapshots.Dequeue()() : new ProviderJobSnapshot(AiJobStatus.Running, null, null, null));
        }
        public Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken ct) => Task.FromResult(OnCancel());
        public Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class Registry(ICloudAiProvider? p) : ICloudProviderRegistry
    {
        public IReadOnlyList<string> ProviderIds => p is null ? [] : [p.ProviderId];
        public ICloudAiProvider? Find(string providerId) => p?.ProviderId == providerId ? p : null;
    }

    private sealed class Rig
    {
        public FakeProvider Provider = new();
        public ICloudUsageStore Usage = new InMemoryCloudUsageStore();
        public ICloudJobStore Jobs = new InMemoryCloudJobStore();
        public List<TimeSpan> Delays = [];
        public FakeSettings Settings;
        public CloudBudgetService Budget;
        public AiJobManager Manager;

        public Rig(CloudAiSettings? cloud = null)
        {
            Settings = new FakeSettings(cloud ?? new CloudAiSettings { Enabled = true });
            Budget = new CloudBudgetService(Usage, Settings, () => Now);
            Manager = Build();
        }

        public AiJobManager Build() => new(Jobs, Usage, new Registry(Provider), Budget, () => Now,
            (d, _) => { Delays.Add(d); return Task.CompletedTask; }, () => 1.0);
    }

    private static AiJobRequest Request() => new()
    {
        JobId = Guid.NewGuid(), ProviderId = "prov-1", EndpointId = "ep-1", ProviderModelId = "x-2",
        CapabilityId = CloudCapabilities.TextToVideo, Parameters = new Dictionary<string, string> { ["prompt"] = "um gato" },
    };

    private static CloudCostEstimate Estimate(decimal amount, string currency = "USD") =>
        new(amount, amount, amount * 1.2m, currency, true, [], Now);

    // ---------- envio ----------

    [Fact]
    public async Task Envio_aceito_vira_Submitted_grava_a_estimativa_e_persiste_a_tarefa()
    {
        var rig = new Rig();
        var (job, budget) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        Assert.True(budget.Allowed);
        Assert.Equal(AiJobStatus.Submitted, job.Status);
        Assert.Equal("tarefa-1", job.ProviderTaskId);
        var usage = Assert.Single(rig.Usage.Read(Now.AddDays(-1), Now.AddDays(1)));
        Assert.Equal(0.8m, usage.Estimated);
        Assert.Null(usage.Reported);
        Assert.Equal(job.Id, Assert.Single(rig.Jobs.Load()).Id);
    }

    [Fact]
    public async Task Timeout_ambiguo_no_envio_vira_Unknown_e_nunca_reenvia()
    {
        var rig = new Rig();
        rig.Provider.OnSubmit = _ => throw new CloudCallFailedException("timeout", "sem resposta", ambiguous: true, null, retryable: true);
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        Assert.Equal(AiJobStatus.Unknown, job.Status);
        Assert.Equal(1, rig.Provider.SubmitCalls);
        Assert.Empty(rig.Usage.Read(Now.AddDays(-1), Now.AddDays(1)));
        await rig.Manager.RefreshAsync(job.Id);
        Assert.Equal(1, rig.Provider.SubmitCalls);
    }

    [Fact]
    public async Task Falha_definitiva_no_envio_libera_a_reserva_do_orcamento()
    {
        var rig = new Rig(new CloudAiSettings { Enabled = true, DailyLimit = 1m });
        rig.Provider.OnSubmit = _ => new ProviderSubmitResult(false, null, "unauthorized");
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        Assert.Equal(AiJobStatus.Failed, job.Status);
        Assert.Equal("unauthorized", job.SafeErrorCode);

        rig.Provider.OnSubmit = _ => new ProviderSubmitResult(true, "t2");
        var (second, budget) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        Assert.True(budget.Allowed);
        Assert.Equal(AiJobStatus.Submitted, second.Status);
    }

    [Fact]
    public async Task Sem_adaptador_nao_envia_e_registra_a_falha()
    {
        var rig = new Rig();
        var manager = new AiJobManager(rig.Jobs, rig.Usage, new Registry(null), rig.Budget, () => Now);
        var (job, _) = await manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        Assert.Equal("adapter-missing", job.SafeErrorCode);
        Assert.Equal(0, rig.Provider.SubmitCalls);
    }

    // ---------- orçamento ----------

    [Fact]
    public async Task Reserva_impede_que_envios_simultaneos_estourem_o_limite_diario()
    {
        var rig = new Rig(new CloudAiSettings { Enabled = true, DailyLimit = 1m });
        var (a, ba) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.6m), "m");
        var (b, bb) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.6m), "m");
        Assert.True(ba.Allowed);
        Assert.Equal(AiJobStatus.Submitted, a.Status);
        Assert.Equal(BudgetBlock.DailyLimit, bb.Block);
        Assert.Equal(AiJobStatus.Failed, b.Status);
        Assert.Equal(1, rig.Provider.SubmitCalls);
    }

    [Fact]
    public void Limites_por_operacao_mes_moeda_e_preco_desconhecido()
    {
        var rig = new Rig(new CloudAiSettings { Enabled = true, PerJobLimit = 1m, MonthlyLimit = 5m });
        Assert.Equal(BudgetBlock.PerJobLimit, rig.Budget.Check(Estimate(1m)).Block); // máximo 1,2 > 1
        Assert.Equal(BudgetBlock.CurrencyMismatch, rig.Budget.Check(Estimate(0.1m, "BRL")).Block);
        Assert.True(rig.Budget.Check(Estimate(0.5m)).Allowed);

        rig.Usage.Append(new CloudUsageEntry(Guid.NewGuid(), Now, "prov-1", "m", 4.8m, null, "USD"));
        Assert.Equal(BudgetBlock.MonthlyLimit, rig.Budget.Check(Estimate(0.5m)).Block);

        var unknown = new CloudCostEstimate(null, null, null, "USD", true, [], Now);
        Assert.Equal(BudgetBlock.PriceUnknown, rig.Budget.Check(unknown).Block);
        var permissive = new Rig(new CloudAiSettings { Enabled = true, BlockWhenPriceUnknown = false });
        Assert.True(permissive.Budget.Check(unknown).Allowed);
    }

    [Fact]
    public void Sem_limites_nada_bloqueia_mesmo_em_outra_moeda()
    {
        var rig = new Rig();
        Assert.True(rig.Budget.Check(Estimate(1000m, "BRL")).Allowed);
    }

    // ---------- consulta ----------

    [Fact]
    public async Task Conclusao_reconcilia_o_custo_reportado_e_libera_a_reserva()
    {
        var rig = new Rig(new CloudAiSettings { Enabled = true, DailyLimit = 1m });
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1, 0.5m, null));
        var done = await rig.Manager.RefreshAsync(job.Id);
        Assert.Equal(AiJobStatus.Completed, done!.Status);
        Assert.Equal(0.5m, done.ActualCost);

        var merged = Assert.Single(rig.Usage.Read(Now.AddDays(-1), Now.AddDays(1)));
        Assert.Equal(0.8m, merged.Estimated);
        Assert.Equal(0.5m, merged.Reported);
        Assert.Equal(0.5m, merged.Amount);
        // gasto real 0,5 e nenhuma reserva: cabe mais 0,4
        Assert.True(rig.Budget.Check(Estimate(0.4m)).Allowed);
    }

    [Fact]
    public async Task Leitura_com_erro_transitorio_tenta_de_novo_respeitando_Retry_After()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        var calls = 0;
        rig.Provider.Snapshots.Enqueue(() => { calls++; throw new CloudCallFailedException("rate-limited", "limite", false, TimeSpan.FromSeconds(7), retryable: true); });
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Running, 0.3, null, null));
        var updated = await rig.Manager.RefreshAsync(job.Id);
        Assert.Equal(AiJobStatus.Running, updated!.Status);
        Assert.Equal(1, calls);
        Assert.Contains(TimeSpan.FromSeconds(7), rig.Delays);
    }

    [Fact]
    public async Task Leitura_que_continua_falhando_mantem_o_estado_e_registra_o_codigo()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        for (var i = 0; i < 6; i++)
            rig.Provider.Snapshots.Enqueue(() => throw new CloudCallFailedException("server-error", "falha", false, null, retryable: true));
        var updated = await rig.Manager.RefreshAsync(job.Id);
        Assert.Equal(AiJobStatus.Submitted, updated!.Status);
        Assert.Equal("server-error", updated.SafeErrorCode);
    }

    [Fact]
    public async Task Espera_usa_recuo_exponencial_limitado_ate_concluir()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        for (var i = 0; i < 6; i++) rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Running, null, null, null));
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1, 0.1m, null));
        var done = await rig.Manager.WaitAsync(job.Id);
        Assert.Equal(AiJobStatus.Completed, done!.Status);
        Assert.Equal([2, 4, 8, 16, 30, 30], rig.Delays.Select(d => (int)d.TotalSeconds).ToArray()); // random=1 → fator 1,0; teto de 30 s
    }

    // ---------- cancelamento ----------

    [Fact]
    public async Task Cancelamento_confirmado_pelo_provedor_vira_Cancelled()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        Assert.Equal(CancelOutcome.CancelledAtProvider, await rig.Manager.CancelAsync(job.Id, endpointSupportsCancel: true));
        Assert.Equal(AiJobStatus.Cancelled, rig.Manager.Jobs[0].Status);
    }

    [Fact]
    public async Task Sem_cancelamento_real_o_acompanhamento_continua_e_so_o_segundo_pedido_para_de_consultar()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        Assert.Equal(CancelOutcome.CancelRefused, await rig.Manager.CancelAsync(job.Id, endpointSupportsCancel: false));
        var current = rig.Manager.Jobs[0];
        Assert.Equal(AiJobStatus.CancelRequested, current.Status); // nunca "Cancelled" sem confirmação
        Assert.Equal(AiJobManager.CancelRefusedCode, current.SafeErrorCode);
        var before = rig.Provider.GetCalls;
        await rig.Manager.RefreshAsync(job.Id);
        Assert.True(rig.Provider.GetCalls > before); // o resultado ainda pode chegar

        Assert.Equal(CancelOutcome.TrackingStopped, await rig.Manager.CancelAsync(job.Id, endpointSupportsCancel: false));
        Assert.Equal(AiJobManager.TrackingStoppedCode, rig.Manager.Jobs[0].SafeErrorCode);
        before = rig.Provider.GetCalls;
        await rig.Manager.RefreshAsync(job.Id);
        Assert.Equal(before, rig.Provider.GetCalls);

        rig.Manager.ReopenStopped(TimeSpan.FromHours(2)); // ao reabrir o programa a tarefa volta a ser acompanhada
        Assert.Equal(AiJobManager.CancelRefusedCode, rig.Manager.Jobs[0].SafeErrorCode);
    }

    [Fact]
    public async Task Provedor_que_nao_confirma_o_cancelamento_segue_acompanhado()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        rig.Provider.OnCancel = () => new ProviderCancelResult(false);
        Assert.Equal(CancelOutcome.CancelRefused, await rig.Manager.CancelAsync(job.Id, endpointSupportsCancel: true));
        Assert.NotEqual(AiJobStatus.Cancelled, rig.Manager.Jobs[0].Status);
    }

    [Fact]
    public async Task Cancelar_tarefa_inexistente_devolve_NotFound()
    {
        var rig = new Rig();
        Assert.Equal(CancelOutcome.NotFound, await rig.Manager.CancelAsync(Guid.NewGuid(), true));
    }

    // ---------- reinício ----------

    [Fact]
    public async Task Depois_de_reiniciar_tarefa_sem_id_fica_incerta_e_as_com_id_sao_consultadas_e_reservadas()
    {
        var rig = new Rig(new CloudAiSettings { Enabled = true, DailyLimit = 1m });
        var runningId = Guid.NewGuid();
        rig.Jobs.Save(
        [
            new AiJobRecord { Id = Guid.NewGuid(), ProviderId = "prov-1", EndpointId = "ep-1", ModelId = "m", CapabilityId = "text-to-video", Status = AiJobStatus.Queued, CreatedAt = Now, UpdatedAt = Now },
            new AiJobRecord { Id = runningId, ProviderId = "prov-1", EndpointId = "ep-1", ModelId = "m", CapabilityId = "text-to-video", Status = AiJobStatus.Running, CreatedAt = Now, UpdatedAt = Now, ProviderTaskId = "t9", EstimatedCost = 0.8m, Currency = "USD" },
        ]);
        // o histórico de consumo (gravado ao enviar) sobrevive ao reinício e leva a estimativa da tarefa aberta
        rig.Usage.Append(new CloudUsageEntry(runningId, Now, "prov-1", "m", 0.8m, null, "USD"));
        var manager = rig.Build();
        await manager.ResumeAsync();
        var jobs = manager.Jobs;
        Assert.Equal(AiJobStatus.Unknown, jobs.Single(j => j.ProviderTaskId is null).Status);
        Assert.Equal(1, rig.Provider.GetCalls);
        // a tarefa aberta segue contando 0,8 (uma vez só): mais 0,5 passaria de 1,0
        Assert.Equal(BudgetBlock.DailyLimit, rig.Budget.Check(Estimate(0.5m)).Block);
    }

    [Fact]
    public async Task Tarefa_em_andamento_conta_uma_vez_so_no_limite_diario()
    {
        // Limite 1,00; uma tarefa de 0,60 em andamento: um novo envio de 0,30 cabe (0,90). Antes contava 0,60 duas vezes e bloqueava.
        var rig = new Rig(new CloudAiSettings { Enabled = true, DailyLimit = 1m });
        var (job, budget) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.6m), "m");
        Assert.True(budget.Allowed);
        Assert.Equal(AiJobStatus.Submitted, job.Status);

        Assert.True(rig.Budget.Check(Estimate(0.3m)).Allowed);
        Assert.Equal(BudgetBlock.DailyLimit, rig.Budget.Check(Estimate(0.5m)).Block);
    }

    [Fact]
    public async Task Tarefas_sobrevivem_a_um_novo_gerenciador()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "m");
        Assert.Equal(job.Id, Assert.Single(rig.Build().Jobs).Id);
    }

    // ---------- planejador local-first ----------

    private sealed class LocalRegistry(params ModelCapability[] available) : IModelRegistry
    {
        public IReadOnlyList<InstalledModel> Installed => [];
        public InstalledModel? Find(ModelCapability capability) => null;
        public bool IsAvailable(ModelCapability capability) => available.Contains(capability);
        public Task<InstalledModel> InstallAsync(string packagePath, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task RemoveAsync(string id, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<bool> VerifyAsync(string id, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public void Refresh() { }
        public event EventHandler? Changed { add { } remove { } }
    }

    [Fact]
    public void Planejador_prefere_o_modelo_local_instalado_e_nunca_cai_para_a_nuvem_sozinho()
    {
        var planner = new AiExecutionPlanner(new LocalRegistry(ModelCapability.SpeechRecognition), new FakeSettings(new CloudAiSettings { Enabled = true }));
        var plan = planner.Plan(new AiOperationRequest(CloudCapabilities.SpeechToText));
        Assert.Equal(AiExecutionRoute.Local, plan.Route);
        Assert.False(plan.CloudOffered);
        Assert.False(plan.AutomaticCloudFallback);
        Assert.True(planner.Plan(new AiOperationRequest(CloudCapabilities.SpeechToText, UserWantsCloud: true)).CloudOffered);
    }

    [Fact]
    public void Sem_o_modelo_local_oferece_instalar_ou_a_nuvem_so_se_ela_estiver_ligada()
    {
        var on = new AiExecutionPlanner(new LocalRegistry(), new FakeSettings(new CloudAiSettings { Enabled = true }));
        var off = new AiExecutionPlanner(new LocalRegistry(), new FakeSettings(new CloudAiSettings()));
        Assert.Equal(AiExecutionRoute.LocalModelMissing, on.Plan(new AiOperationRequest(CloudCapabilities.BackgroundRemoval)).Route);
        Assert.True(on.Plan(new AiOperationRequest(CloudCapabilities.BackgroundRemoval)).CloudOffered);
        Assert.False(off.Plan(new AiOperationRequest(CloudCapabilities.BackgroundRemoval)).CloudOffered);
    }

    [Fact]
    public void Sem_equivalente_local_so_a_nuvem_atende_se_estiver_ligada()
    {
        var off = new AiExecutionPlanner(new LocalRegistry(), new FakeSettings(new CloudAiSettings()));
        var plan = off.Plan(new AiOperationRequest(CloudCapabilities.TextToVideo));
        Assert.Equal(AiExecutionRoute.CloudOnly, plan.Route);
        Assert.False(plan.CloudOffered);
        Assert.False(plan.AutomaticCloudFallback);
    }

    // ---------- armazenamento em disco ----------

    private static (AppPaths Paths, string Root) TempPaths()
    {
        var root = Path.Combine(Path.GetTempPath(), "med-nuvem-teste-" + Guid.NewGuid().ToString("N"));
        return (new AppPaths(Path.Combine(root, "r"), Path.Combine(root, "l")), root);
    }

    [Fact]
    public void Consumo_em_JSON_Lines_funde_estimativa_e_reportado_e_ignora_linha_corrompida()
    {
        var (paths, root) = TempPaths();
        try
        {
            var store = new JsonlCloudUsageStore(paths);
            var id = Guid.NewGuid();
            store.Append(new CloudUsageEntry(id, Now, "prov-1", "m", 0.8m, null, "USD"));
            store.Append(new CloudUsageEntry(id, Now.AddMinutes(5), "prov-1", "m", null, 0.5m, "USD"));
            store.Append(new CloudUsageEntry(Guid.NewGuid(), Now.AddMonths(-1), "prov-1", "m", 1m, null, "USD"));
            File.AppendAllText(Path.Combine(paths.LocalData, "nuvem", "consumo-2026-12.jsonl"), "{linha cortada\n");

            var december = store.Read(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));
            var entry = Assert.Single(december);
            Assert.Equal(0.8m, entry.Estimated);
            Assert.Equal(0.5m, entry.Reported);
            Assert.Equal(2, store.Read(Now.AddMonths(-2), Now.AddDays(1)).Count);
            Assert.True(File.Exists(Path.Combine(paths.LocalData, "nuvem", "consumo-2026-11.jsonl")));
            Assert.DoesNotContain("apikey", File.ReadAllText(Path.Combine(paths.LocalData, "nuvem", "consumo-2026-12.jsonl")), StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void Tarefas_em_disco_fazem_ida_e_volta_e_recuperam_do_backup_se_o_arquivo_estiver_corrompido()
    {
        var (paths, root) = TempPaths();
        try
        {
            var store = new JsonCloudJobStore(paths);
            Assert.Empty(store.Load());
            var job = new AiJobRecord { Id = Guid.NewGuid(), ProviderId = "prov-1", ModelId = "m", CapabilityId = "text-to-video", Status = AiJobStatus.Running, CreatedAt = Now, UpdatedAt = Now, ProviderTaskId = "t1" };
            store.Save([job]);
            store.Save([job with { Status = AiJobStatus.Completed }]); // cria o .bak com a versão anterior
            Assert.Equal(AiJobStatus.Completed, Assert.Single(store.Load()).Status);

            File.WriteAllText(Path.Combine(paths.LocalData, "nuvem", "jobs.json"), "{{{ corrompido");
            Assert.Equal(AiJobStatus.Running, Assert.Single(store.Load()).Status);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    // ---------- arquivos que a tarefa deixou no provedor ----------

    private static readonly string[] RemoteFiles = ["asset_1", "asset_2"];

    private async Task<(Rig Rig, AiJobRecord Job)> SubmittedWithFiles()
    {
        var rig = new Rig();
        rig.Provider.OnSubmit = _ => new ProviderSubmitResult(true, "tarefa-1", null, RemoteFiles);
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        return (rig, job);
    }

    [Fact]
    public async Task Excluir_tarefa_terminada_tira_do_historico_gravado_e_so_ela()
    {
        var rig = new Rig();
        var (done, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");
        var (other, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        await rig.Manager.RefreshAsync(done.Id);

        Assert.Equal(AiJobManager.RemoveOutcome.Removed, await rig.Manager.RemoveAsync(done.Id));

        Assert.Equal(other.Id, Assert.Single(rig.Manager.Jobs).Id);
        Assert.Equal(other.Id, Assert.Single(rig.Jobs.Load()).Id); // e o arquivo de histórico também
        Assert.Equal(AiJobManager.RemoveOutcome.NotFound, await rig.Manager.RemoveAsync(done.Id));
    }

    [Fact]
    public async Task Tarefa_em_execucao_nao_pode_ser_excluida()
    {
        var rig = new Rig();
        var (job, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");

        Assert.Equal(AiJobManager.RemoveOutcome.StillRunning, await rig.Manager.RemoveAsync(job.Id));
        Assert.Single(rig.Manager.Jobs);
    }

    [Fact]
    public async Task Excluir_tarefa_com_arquivos_no_provedor_apaga_antes_e_se_nao_der_ela_fica()
    {
        var (rig, job) = await SubmittedWithFiles();
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        rig.Provider.CleanupUnavailable = true; // sem conexão no fim da tarefa
        await rig.Manager.RefreshAsync(job.Id);

        Assert.Equal(AiJobManager.RemoveOutcome.RemoteFilesPending, await rig.Manager.RemoveAsync(job.Id));
        Assert.Single(rig.Manager.Jobs); // os ids não se perdem

        rig.Provider.CleanupUnavailable = false; // voltou a conexão
        Assert.Equal(AiJobManager.RemoveOutcome.Removed, await rig.Manager.RemoveAsync(job.Id));
        Assert.Equal(RemoteFiles, rig.Provider.Deleted);
        Assert.Empty(rig.Manager.Jobs);
    }

    [Fact]
    public async Task Limpar_com_falhas_remove_so_as_que_falharam()
    {
        var rig = new Rig();
        var (ok, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");
        var (bad, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        await rig.Manager.RefreshAsync(ok.Id);
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Failed, 1.0, null, "generation-failed"));
        await rig.Manager.RefreshAsync(bad.Id);

        var (removed, kept) = await rig.Manager.RemoveFinishedAsync(j => j.Status == AiJobStatus.Failed);

        Assert.Equal((1, 0), (removed, kept));
        Assert.Equal(AiJobStatus.Completed, Assert.Single(rig.Manager.Jobs).Status); // a concluída continua
    }

    [Fact]
    public async Task Limpar_concluidas_remove_as_terminadas_e_mantem_as_abertas_e_as_com_arquivos_pendentes()
    {
        var rig = new Rig();
        var (finished, _) = await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m");
        await rig.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.2m), "m"); // segue aberta
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        await rig.Manager.RefreshAsync(finished.Id);

        var (removed, kept) = await rig.Manager.RemoveFinishedAsync();

        Assert.Equal((1, 0), (removed, kept));
        Assert.Single(rig.Manager.Jobs); // só a aberta
    }

    [Fact]
    public async Task Ids_dos_arquivos_no_provedor_ficam_gravados_com_a_tarefa_e_nada_e_apagado_enquanto_ela_roda()
    {
        var (rig, job) = await SubmittedWithFiles();
        Assert.Equal(RemoteFiles, job.RemoteFileIds);
        Assert.Equal(RemoteFiles, Assert.Single(rig.Jobs.Load()).RemoteFileIds);

        await rig.Manager.RefreshAsync(job.Id); // ainda rodando
        Assert.Empty(rig.Provider.Deleted);
    }

    [Theory]
    [InlineData(AiJobStatus.Completed)]
    [InlineData(AiJobStatus.Failed)]
    public async Task Tarefa_que_termina_apaga_os_arquivos_e_limpa_os_ids_no_historico(AiJobStatus final)
    {
        var (rig, job) = await SubmittedWithFiles();
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(final, 1.0, null, final == AiJobStatus.Failed ? "generation-failed" : null));

        var updated = await rig.Manager.RefreshAsync(job.Id);

        Assert.Equal(RemoteFiles, rig.Provider.Deleted);
        Assert.Empty(updated!.RemoteFileIds);
        Assert.Empty(Assert.Single(rig.Jobs.Load()).RemoteFileIds);
        await rig.Manager.RefreshAsync(job.Id); // já terminou: nada mais é apagado
        Assert.Equal(2, rig.Provider.Deleted.Count);
    }

    [Fact]
    public async Task Limpeza_pendente_e_repetida_na_proxima_consulta_sem_reiniciar()
    {
        var (rig, job) = await SubmittedWithFiles();
        rig.Provider.CleanupUnavailable = true;
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        await rig.Manager.RefreshAsync(job.Id);
        Assert.Empty(rig.Provider.Deleted);

        rig.Provider.CleanupUnavailable = false; // a conexão voltou
        var again = await rig.Manager.RefreshAsync(job.Id); // a tarefa já é final: ainda assim a limpeza roda

        Assert.Equal(RemoteFiles, rig.Provider.Deleted);
        Assert.Empty(again!.RemoteFileIds);
    }

    [Fact]
    public async Task Sem_conexao_para_apagar_os_ids_ficam_e_a_limpeza_roda_depois_de_reiniciar()
    {
        var (rig, job) = await SubmittedWithFiles();
        rig.Provider.CleanupUnavailable = true;
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));

        var updated = await rig.Manager.RefreshAsync(job.Id);

        Assert.Equal(AiJobStatus.Completed, updated!.Status); // a falha da limpeza não muda o estado da tarefa
        Assert.Equal(RemoteFiles, updated.RemoteFileIds);
        Assert.Empty(rig.Provider.Deleted);

        rig.Provider.CleanupUnavailable = false;
        var restarted = rig.Build(); // outro processo: lê o historico gravado
        await restarted.ResumeAsync();

        Assert.Equal(RemoteFiles, rig.Provider.Deleted);
        Assert.Empty(Assert.Single(rig.Jobs.Load()).RemoteFileIds);
    }

    [Fact]
    public async Task Cancelamento_confirmado_apaga_os_arquivos_e_limpar_terminadas_preserva_o_que_ainda_nao_foi_apagado()
    {
        var (rig, job) = await SubmittedWithFiles();
        rig.Provider.CleanupUnavailable = true;
        rig.Provider.Snapshots.Enqueue(() => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
        await rig.Manager.RefreshAsync(job.Id);

        rig.Manager.ClearFinished(); // a limpeza ainda não conseguiu: a tarefa fica na lista até apagar
        Assert.Single(rig.Manager.Jobs);

        var other = new Rig();
        other.Provider.OnSubmit = _ => new ProviderSubmitResult(true, "tarefa-2", null, ["asset_9"]);
        var (second, _) = await other.Manager.SubmitAsync(Request(), CloudCapabilities.TextToVideo, Estimate(0.8m), "modelo-x");
        await other.Manager.CancelAsync(second.Id, endpointSupportsCancel: true);
        Assert.Equal(["asset_9"], other.Provider.Deleted);
        Assert.Empty(other.Manager.Jobs.Single().RemoteFileIds);
    }
}
