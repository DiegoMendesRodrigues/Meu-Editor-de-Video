// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>Resultado do cancelamento de uma tarefa.</summary>
public enum CancelOutcome
{
    NotFound,

    /// <summary>O provedor confirmou o cancelamento.</summary>
    CancelledAtProvider,

    /// <summary>Sem cancelamento real: só o acompanhamento foi interrompido e o provedor ainda pode concluir e cobrar.</summary>
    TrackingStopped,

    /// <summary>O provedor recusou cancelar (tarefa já em execução): o acompanhamento continua e o resultado será baixado ao concluir.</summary>
    CancelRefused,
}

/// <summary>
/// Ciclo de vida das tarefas na nuvem: envio com orçamento reservado, consulta com recuo e jitter, cancelamento honesto e
/// retomada após reiniciar. Regras: um envio cobrado nunca é repetido sozinho; timeout depois do envio vira
/// <see cref="AiJobStatus.Unknown"/> (consulta-se antes de reenviar); a reserva só sai quando a tarefa termina.
/// </summary>
public sealed class AiJobManager
{
    /// <summary>Código de erro que marca "acompanhamento interrompido" numa tarefa em <see cref="AiJobStatus.CancelRequested"/>.</summary>
    public const string TrackingStoppedCode = "tracking-stopped";

    /// <summary>O provedor recusou o cancelamento: a tarefa segue acompanhada e, se concluir, o resultado é baixado.</summary>
    public const string CancelRefusedCode = "cancel-refused";

    private static readonly TimeSpan BaseDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan MaxDelay = TimeSpan.FromSeconds(30);
    private const int ReadRetries = 3;

    private readonly ICloudJobStore _store;
    private readonly ICloudUsageStore _usage;
    private readonly ICloudProviderRegistry _providers;
    private readonly CloudBudgetService _budget;
    private readonly Func<DateTimeOffset> _clock;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;
    private readonly Func<double> _random;
    private readonly Lock _gate = new();
    private List<AiJobRecord> _jobs;

    public AiJobManager(
        ICloudJobStore store, ICloudUsageStore usage, ICloudProviderRegistry providers, CloudBudgetService budget,
        Func<DateTimeOffset>? clock = null, Func<TimeSpan, CancellationToken, Task>? delay = null, Func<double>? random = null)
    {
        _store = store;
        _usage = usage;
        _providers = providers;
        _budget = budget;
        _clock = clock ?? (() => DateTimeOffset.Now);
        _delay = delay ?? Task.Delay;
        _random = random ?? Random.Shared.NextDouble;
        _jobs = [.. store.Load()];
    }

    public event EventHandler? Changed;

    public IReadOnlyList<AiJobRecord> Jobs
    {
        get { lock (_gate) return [.. _jobs.OrderByDescending(j => j.CreatedAt)]; }
    }

    public static bool IsFinal(AiJobStatus s) => s is AiJobStatus.Completed or AiJobStatus.Failed or AiJobStatus.Cancelled;

    /// <summary>
    /// Reserva o orçamento, registra a tarefa e a envia. Recusa antes de qualquer chamada se o orçamento bloquear. Nunca repete
    /// o envio: falha ambígua vira <see cref="AiJobStatus.Unknown"/>.
    /// </summary>
    public async Task<(AiJobRecord Job, BudgetDecision Budget)> SubmitAsync(
        AiJobRequest request, string capabilityId, CloudCostEstimate estimate, string modelId, CancellationToken cancellationToken = default,
        AiJobEditContext? editContext = null)
    {
        var now = _clock();
        var job = new AiJobRecord
        {
            Id = request.JobId, ProviderId = request.ProviderId, EndpointId = request.EndpointId, ModelId = modelId, CapabilityId = capabilityId,
            Status = AiJobStatus.Queued, CreatedAt = now, UpdatedAt = now, EstimatedCost = estimate.Expected, Currency = estimate.Currency,
            EditContext = editContext,
        };
        var decision = _budget.TryReserve(job.Id, estimate);
        if (!decision.Allowed) return (job with { Status = AiJobStatus.Failed, SafeErrorCode = "budget-" + decision.Block }, decision);

        var adapter = _providers.Find(request.ProviderId);
        if (adapter is null)
        {
            _budget.Release(job.Id);
            return Track(job with { Status = AiJobStatus.Failed, SafeErrorCode = "adapter-missing" }, decision);
        }

        Upsert(job); // gravado ANTES do envio: se o aplicativo cair no meio, a tarefa reaparece como incerta
        ProviderSubmitResult result;
        try
        {
            result = await adapter.SubmitAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (CloudCallFailedException ex) when (ex.Ambiguous)
        {
            return (Upsert(job with { Status = AiJobStatus.Unknown, SafeErrorCode = ex.Code, UpdatedAt = _clock(), RemoteFileIds = ex.RemoteFileIds, ProviderMessage = ex.ProviderMessage }), decision);
        }
        catch (CloudCallFailedException ex)
        {
            _budget.Release(job.Id);
            return (Upsert(job with { Status = AiJobStatus.Failed, SafeErrorCode = ex.Code, UpdatedAt = _clock(), RemoteFileIds = ex.RemoteFileIds, ProviderMessage = ex.ProviderMessage }), decision);
        }
        catch (OperationCanceledException)
        {
            // cancelado durante o envio: pode ter chegado ao provedor
            Upsert(job with { Status = AiJobStatus.Unknown, SafeErrorCode = "cancelled-during-submit", UpdatedAt = _clock() });
            throw;
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or TimeoutException)
        {
            return (Upsert(job with { Status = AiJobStatus.Unknown, SafeErrorCode = "network", UpdatedAt = _clock() }), decision);
        }

        if (!result.Accepted)
        {
            _budget.Release(job.Id);
            return (Upsert(job with { Status = AiJobStatus.Failed, SafeErrorCode = result.SafeErrorCode ?? "rejected", UpdatedAt = _clock(), ProviderMessage = result.ProviderMessage }), decision);
        }

        _usage.Append(new CloudUsageEntry(job.Id, _clock(), request.ProviderId, modelId, estimate.Expected, null, estimate.Currency));
        // Daqui em diante o valor conta pelo histórico de consumo; a reserva só cobre o intervalo até a gravação (senão contaria em dobro).
        _budget.Release(job.Id);
        return (Upsert(job with { Status = AiJobStatus.Submitted, ProviderTaskId = result.ProviderTaskId, UpdatedAt = _clock(), RemoteFileIds = result.RemoteFileIds ?? [] }), decision);
    }

    /// <summary>
    /// Apaga do armazenamento do provedor os arquivos que a tarefa deixou lá (só quando ela já terminou). Os ids ficam gravados com a
    /// tarefa, então isto também roda depois de reiniciar o aplicativo. Se não foi possível tentar (sem chave ou sem conexão) os ids
    /// ficam para a próxima vez.
    /// </summary>
    private async Task<AiJobRecord> CleanUpRemoteFilesAsync(AiJobRecord job, CancellationToken cancellationToken)
    {
        if (job.RemoteFileIds.Count == 0 || job.ProviderId is null || _providers.Find(job.ProviderId) is not ICloudRemoteFileCleanup cleanup) return job;
        try
        {
            await cleanup.DeleteRemoteFilesAsync(job.RemoteFileIds, cancellationToken).ConfigureAwait(false);
        }
        catch (CloudCallFailedException)
        {
            return job;
        }
        return Upsert(job with { RemoteFileIds = [], UpdatedAt = _clock() });
    }

    /// <summary>Consulta a tarefa no provedor (leitura: pode repetir com recuo se o erro for transitório) e atualiza estado e custo.</summary>
    public async Task<AiJobRecord?> RefreshAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = Find(id);
        if (job is not null && IsFinal(job.Status) && job.RemoteFileIds.Count > 0) return await CleanUpRemoteFilesAsync(job, cancellationToken).ConfigureAwait(false);
        if (job is null || IsFinal(job.Status) || job.ProviderTaskId is null || job.ProviderId is null) return job;
        if (job.Status == AiJobStatus.CancelRequested && job.SafeErrorCode == TrackingStoppedCode) return job;
        if (_providers.Find(job.ProviderId) is not { } adapter) return job;

        ProviderJobSnapshot snapshot;
        try
        {
            snapshot = await ReadWithRetryAsync(() => adapter.GetJobAsync(job.ProviderTaskId, cancellationToken), cancellationToken).ConfigureAwait(false);
        }
        catch (CloudCallFailedException ex)
        {
            // não conseguiu consultar: mantém o estado e a reserva; tenta de novo na próxima rodada
            return Upsert(job with { SafeErrorCode = ex.Code, UpdatedAt = _clock() });
        }

        var updated = job with
        {
            Status = snapshot.Status, ActualCost = snapshot.ReportedCost ?? job.ActualCost, SafeErrorCode = snapshot.SafeErrorCode, UpdatedAt = _clock(),
        };
        // Cancelamento recusado: enquanto a tarefa não termina, o aviso continua na tela.
        if (job.Status == AiJobStatus.CancelRequested && job.SafeErrorCode == CancelRefusedCode && !IsFinal(updated.Status))
            updated = updated with { Status = AiJobStatus.CancelRequested, SafeErrorCode = CancelRefusedCode };
        if (IsFinal(updated.Status))
        {
            _budget.Release(job.Id);
            if (snapshot.ReportedCost is { } cost && job.ProviderId is { } p)
                _usage.Append(new CloudUsageEntry(job.Id, _clock(), p, job.ModelId, null, cost, job.Currency));
        }
        var saved = Upsert(updated);
        return IsFinal(saved.Status) ? await CleanUpRemoteFilesAsync(saved, cancellationToken).ConfigureAwait(false) : saved;
    }

    /// <summary>Consulta até a tarefa terminar, com recuo exponencial e jitter (e respeitando <c>Retry-After</c> nas leituras).</summary>
    public async Task<AiJobRecord?> WaitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var attempt = 0;
        while (true)
        {
            var job = await RefreshAsync(id, cancellationToken).ConfigureAwait(false);
            if (job is null || IsFinal(job.Status) || job.ProviderTaskId is null) return job;
            if (job.Status == AiJobStatus.CancelRequested && job.SafeErrorCode == TrackingStoppedCode) return job;
            await _delay(Backoff(attempt++), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Cancela. Só vira <see cref="AiJobStatus.Cancelled"/> quando o provedor confirma; sem cancelamento real a tarefa fica
    /// <see cref="AiJobStatus.CancelRequested"/> com o aviso "acompanhamento interrompido" e o custo pode ainda ser cobrado.
    /// </summary>
    public async Task<CancelOutcome> CancelAsync(Guid id, bool endpointSupportsCancel, CancellationToken cancellationToken = default)
    {
        var job = Find(id);
        if (job is null) return CancelOutcome.NotFound;
        if (IsFinal(job.Status)) return job.Status == AiJobStatus.Cancelled ? CancelOutcome.CancelledAtProvider : CancelOutcome.TrackingStopped;

        // Segundo clique depois de o provedor recusar: o usuário desiste de esperar.
        var refused = job.Status == AiJobStatus.CancelRequested && job.SafeErrorCode == CancelRefusedCode;
        if (endpointSupportsCancel && !refused && job.ProviderTaskId is not null && job.ProviderId is not null && _providers.Find(job.ProviderId) is { } adapter)
        {
            Upsert(job with { Status = AiJobStatus.CancelRequested, UpdatedAt = _clock() });
            try
            {
                if ((await adapter.CancelAsync(job.ProviderTaskId, cancellationToken).ConfigureAwait(false)).Confirmed)
                {
                    _budget.Release(id);
                    await CleanUpRemoteFilesAsync(Upsert(job with { Status = AiJobStatus.Cancelled, UpdatedAt = _clock() }), cancellationToken).ConfigureAwait(false);
                    return CancelOutcome.CancelledAtProvider;
                }
            }
            catch (Exception ex) when (ex is CloudCallFailedException or NotSupportedException) { /* sem confirmação */ }
            Upsert(job with { Status = AiJobStatus.CancelRequested, SafeErrorCode = CancelRefusedCode, UpdatedAt = _clock() });
            return CancelOutcome.CancelRefused;
        }
        // Provedor sem cancelamento: o pedido não pode ser feito, mas a tarefa já existe lá e pode ser cobrada. O primeiro clique
        // mantém o acompanhamento (o resultado é baixado ao concluir); só o segundo clique desiste de esperar.
        if (!refused && job.ProviderTaskId is not null)
        {
            Upsert(job with { Status = AiJobStatus.CancelRequested, SafeErrorCode = CancelRefusedCode, UpdatedAt = _clock() });
            return CancelOutcome.CancelRefused;
        }
        Upsert(job with { Status = AiJobStatus.CancelRequested, SafeErrorCode = TrackingStoppedCode, UpdatedAt = _clock() });
        return CancelOutcome.TrackingStopped;
    }

    /// <summary>
    /// Retoma o acompanhamento de tarefas que ficaram "interrompidas" há menos de <paramref name="maxAge"/>: elas ainda podem concluir
    /// no provedor, e o vídeo pago deve chegar ao usuário (o "parar de esperar" explícito continua valendo na sessão em que foi pedido).
    /// </summary>
    public void ReopenStopped(TimeSpan maxAge)
    {
        foreach (var job in Jobs.Where(j => j.Status == AiJobStatus.CancelRequested && j.SafeErrorCode == TrackingStoppedCode && j.ProviderTaskId is not null && _clock() - j.CreatedAt < maxAge))
            Upsert(job with { SafeErrorCode = CancelRefusedCode, UpdatedAt = _clock() });
    }

    /// <summary>
    /// Depois de reiniciar: tarefa gravada como "na fila" sem id no provedor ficou incerta (o envio pode ter ocorrido); as que
    /// têm id são consultadas. As reservas das tarefas abertas voltam ao orçamento.
    /// </summary>
    public async Task ResumeAsync(CancellationToken cancellationToken = default)
    {
        foreach (var job in Jobs.Where(j => !IsFinal(j.Status)))
        {
            if (job.ProviderTaskId is null)
            {
                if (job.Status is AiJobStatus.Queued or AiJobStatus.Draft)
                    Upsert(job with { Status = AiJobStatus.Unknown, SafeErrorCode = "interrupted", UpdatedAt = _clock() });
                continue;
            }
            // O histórico de consumo (gravado ao enviar) já leva a estimativa das tarefas abertas ao orçamento: não se reserva de novo.
            await RefreshAsync(job.Id, cancellationToken).ConfigureAwait(false);
        }
        // Tarefas que terminaram, mas cujos arquivos no provedor ainda não foram apagados (o aplicativo fechou ou faltou conexão).
        foreach (var job in Jobs.Where(j => IsFinal(j.Status) && j.RemoteFileIds.Count > 0))
            await CleanUpRemoteFilesAsync(job, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Liga a tarefa ao arquivo importado na biblioteca (o histórico guarda o id da mídia, não o conteúdo).</summary>
    public AiJobRecord? SetResult(Guid id, Guid assetId)
    {
        var job = Find(id);
        return job is null ? null : Upsert(job with { ResultAssetId = assetId.ToString(), UpdatedAt = _clock() });
    }

    /// <summary>Grava o nome e o tipo do arquivo baixado (o histórico guarda só o nome, nunca a pasta).</summary>
    public AiJobRecord? SetResultFile(Guid id, string fileName, string mediaKind)
    {
        var job = Find(id);
        return job is null ? null : Upsert(job with { ResultFileName = fileName, ResultMediaKind = mediaKind, UpdatedAt = _clock() });
    }

    /// <summary>Grava os nomes dos arquivos de resultado além do primeiro (só nomes, sem pasta).</summary>
    public AiJobRecord? SetExtraResultFiles(Guid id, IReadOnlyList<string> fileNames)
    {
        var job = Find(id);
        return job is null ? null : Upsert(job with { ExtraResultFiles = fileNames, UpdatedAt = _clock() });
    }

    /// <summary>Liga mais uma mídia importada (trilha extra) à tarefa.</summary>
    public AiJobRecord? AddExtraResultAsset(Guid id, Guid assetId)
    {
        var job = Find(id);
        return job is null ? null : Upsert(job with { ExtraResultAssetIds = [.. job.ExtraResultAssetIds, assetId.ToString()], UpdatedAt = _clock() });
    }

    /// <summary>Resultado de excluir uma tarefa do histórico.</summary>
    public enum RemoveOutcome
    {
        Removed,
        NotFound,

        /// <summary>A tarefa ainda está em execução: cancele antes de excluir.</summary>
        StillRunning,

        /// <summary>A tarefa deixou arquivos no provedor e a limpeza não deu certo: fica no histórico até apagar, para os ids não se perderem.</summary>
        RemoteFilesPending,
    }

    /// <summary>
    /// Exclui uma tarefa terminada do histórico. Se ela deixou arquivos no provedor, tenta apagá-los antes; se não conseguir, a tarefa
    /// fica (senão os arquivos ficariam na conta sem registro). O histórico de consumo e a mídia importada não são tocados.
    /// </summary>
    public async Task<RemoveOutcome> RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = Find(id);
        if (job is null) return RemoveOutcome.NotFound;
        var trackingStopped = job.Status == AiJobStatus.CancelRequested && job.SafeErrorCode == TrackingStoppedCode; // o usuário já parou de esperar
        if (!IsFinal(job.Status) && !trackingStopped) return RemoveOutcome.StillRunning;
        if (trackingStopped) _budget.Release(id);
        if (job.RemoteFileIds.Count > 0)
        {
            job = await CleanUpRemoteFilesAsync(job, cancellationToken).ConfigureAwait(false);
            if (job.RemoteFileIds.Count > 0) return RemoveOutcome.RemoteFilesPending;
        }
        lock (_gate) _jobs.RemoveAll(j => j.Id == id);
        Persist();
        Changed?.Invoke(this, EventArgs.Empty);
        return RemoveOutcome.Removed;
    }

    /// <summary>Exclui todas as tarefas terminadas (tentando antes apagar os arquivos que deixaram no provedor). Devolve quantas saíram e quantas ficaram.</summary>
    public async Task<(int Removed, int Kept)> RemoveFinishedAsync(CancellationToken cancellationToken = default) =>
        await RemoveFinishedAsync(_ => true, cancellationToken).ConfigureAwait(false);

    /// <summary>Exclui as tarefas terminadas que atendem ao filtro (por exemplo, só as que falharam).</summary>
    public async Task<(int Removed, int Kept)> RemoveFinishedAsync(Func<AiJobRecord, bool> filter, CancellationToken cancellationToken = default)
    {
        int removed = 0, kept = 0;
        foreach (var job in Jobs.Where(j => IsFinal(j.Status) && filter(j)))
        {
            if (await RemoveAsync(job.Id, cancellationToken).ConfigureAwait(false) == RemoveOutcome.Removed) removed++;
            else kept++;
        }
        return (removed, kept);
    }

    /// <summary>Remove da lista as tarefas terminadas (o histórico de consumo permanece).</summary>
    public void ClearFinished()
    {
        lock (_gate) _jobs.RemoveAll(j => IsFinal(j.Status) && j.RemoteFileIds.Count == 0); // com arquivos ainda no provedor, fica até a limpeza
        Persist();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private TimeSpan Backoff(int attempt)
    {
        var seconds = Math.Min(MaxDelay.TotalSeconds, BaseDelay.TotalSeconds * Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(seconds * (0.5 + _random() * 0.5));
    }

    private async Task<T> ReadWithRetryAsync<T>(Func<Task<T>> read, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await read().ConfigureAwait(false);
            }
            catch (CloudCallFailedException ex) when (ex.Retryable && attempt < ReadRetries)
            {
                await _delay(ex.RetryAfter ?? Backoff(attempt), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private AiJobRecord? Find(Guid id)
    {
        lock (_gate) return _jobs.FirstOrDefault(j => j.Id == id);
    }

    private (AiJobRecord, BudgetDecision) Track(AiJobRecord job, BudgetDecision decision) => (Upsert(job), decision);

    private AiJobRecord Upsert(AiJobRecord job)
    {
        lock (_gate)
        {
            var i = _jobs.FindIndex(j => j.Id == job.Id);
            if (i < 0) _jobs.Add(job); else _jobs[i] = job;
        }
        Persist();
        Changed?.Invoke(this, EventArgs.Empty);
        return job;
    }

    private void Persist()
    {
        lock (_gate) _store.Save([.. _jobs]);
    }
}
