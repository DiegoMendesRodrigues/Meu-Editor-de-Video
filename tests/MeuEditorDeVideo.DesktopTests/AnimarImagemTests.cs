// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>"Animar esta imagem" na aba IA remota: opções por capacidade, confirmação antes de enviar, tarefas que sobrevivem a reiniciar e inserção depois do clipe.</summary>
public class AnimarImagemTests
{
    private sealed class MemorySecrets : ISecretStore
    {
        private readonly HashSet<SecretKey> _keys = [];

        public bool IsAvailable => true;

        public void Save(SecretKey key, string secret) => _keys.Add(key);

        public string? Get(SecretKey key) => null;

        public bool Exists(SecretKey key) => _keys.Contains(key);

        public void Delete(SecretKey key) => _keys.Remove(key);
    }

    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    /// <summary>Fonte de teste com o catálogo trocado (por exemplo, sem preço) e o MESMO provedor falso entre "sessões".</summary>
    private sealed class Fonte(CloudCatalog catalog, ICloudProviderRegistry providers) : ICentralDeIaFonte
    {
        public CloudCatalog Catalog => catalog;
        public ICloudProviderRegistry Providers => providers;
        public bool IsTestData => true;
    }

    private sealed class Sessao
    {
        public CentralDeIaFonteDeTeste Fonte { get; init; } = new();
        public InMemoryCloudJobStore Jobs { get; init; } = new();
        public FakeDialogService Dialogs { get; } = new() { ConsentAnswer = true };
    }

    private static CentralDeIaServico Servico(bool cloud, bool key, EditorFixture fx, Sessao sessao, ICentralDeIaFonte? fonte = null)
    {
        var settings = new DialogsFakes.MemorySettings(new AppSettings { CloudAi = new CloudAiSettings { Enabled = cloud, EnabledProviders = ["prov-alfa", "prov-beta"] } });
        var secrets = new MemorySecrets();
        if (key) secrets.Save(new SecretKey("prov-alfa"), "chave-de-teste-1234567890");
        return new CentralDeIaServico(fonte ?? sessao.Fonte, settings, sessao.Dialogs, secrets, jobs: sessao.Jobs,
            projects: fx.Services.GetService(typeof(MeuEditorDeVideo.Application.Projects.IProjectService)) as MeuEditorDeVideo.Application.Projects.IProjectService,
            pollInterval: TimeSpan.FromMilliseconds(30));
    }

    private static AnimarImagemViewModel Vm(CentralDeIaServico servico, EditorFixture fx) => new(servico, fx.Editor.Timeline!, new NoNavigation());

    private static (string Path, Guid Asset, Guid Clip) SelectImageClip(EditorFixture fx, MediaKind kind = MediaKind.Image)
    {
        var path = Path.Combine(Path.GetTempPath(), "animar-" + Guid.NewGuid().ToString("N")[..8] + ".png");
        File.WriteAllBytes(path, [137, 80, 78, 71, 13, 10, 26, 10, 1, 2, 3, 4]);
        var timeline = fx.Editor.Timeline!;
        var id = Guid.NewGuid();
        timeline.Execute(new AddMediaAssetsCommand([new MediaAsset { Id = id, Kind = kind, Name = "foto.png", OriginalPath = path, Width = 1024, Height = 1024 }]));
        var seq = timeline.Sequence!;
        var video = seq.Tracks.First(t => t.Kind == TrackKind.Video);
        var add = new AddMediaToTimelineCommand(seq.Id, id, video.Id, null, MediaTime.FromSeconds(30), MediaTime.FromSeconds(5));
        timeline.Execute(add);
        timeline.Select(add.VideoClipId, false);
        return (path, id, add.VideoClipId);
    }

    private static void Pump(Func<bool> done)
    {
        var until = DateTime.UtcNow.AddSeconds(20);
        while (!done() && DateTime.UtcNow < until)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(20);
        }
        Dispatcher.UIThread.RunJobs();
        Assert.True(done());
    }

    [Fact]
    public void Texto_digitado_no_card_sobrevive_a_recriacao_da_tela()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var servico = Servico(true, true, fx, new Sessao());
                var estado = new MeuEditorDeVideo.Presentation.Services.EditorUiState();
                var primeiro = new AnimarImagemViewModel(servico, fx.Editor.Timeline!, new NoNavigation(), estado);
                Assert.True(primeiro.HasOptions);
                primeiro.Prompt = "ondas batendo na praia";
                primeiro.Dispose(); // sair da tela guarda o que foi digitado

                var segundo = new AnimarImagemViewModel(servico, fx.Editor.Timeline!, new NoNavigation(), estado);
                Assert.Equal("ondas batendo na praia", segundo.Prompt);
                segundo.Dispose();
            }
            finally
            {
                File.Delete(path);
            }
        });
    }

    [Fact]
    public void Nuvem_desligada_ou_sem_chave_desabilita_a_acao_com_o_motivo()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var semChave = Vm(Servico(true, false, fx, new Sessao()), fx);
                Assert.False(semChave.HasOptions);
                Assert.False(semChave.CanSend);
                Assert.Contains("Provedores", semChave.DisabledReason);

                var desligada = Vm(Servico(false, true, fx, new Sessao()), fx);
                Assert.False(desligada.CanSend);
                Assert.Contains("nuvem", desligada.DisabledReason, StringComparison.OrdinalIgnoreCase);
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Lista_so_modelos_que_declaram_imagem_para_video_com_provedor_pronto_e_respeita_os_limites()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var vm = Vm(Servico(true, true, fx, new Sessao()), fx);
                // só o provedor com chave (alfa); o modelo de imagem e o de voz não declaram a capacidade
                var option = Assert.Single(vm.Options);
                Assert.Equal("modelo-video", option.Info.Model.Id);
                Assert.Equal("imagem", option.ImageParameter);
                Assert.True(vm.CanSend);
                Assert.Equal(2, vm.MinDuration);
                Assert.Equal(10, vm.MaxDuration);
                Assert.Equal(5, vm.Duration);
                Assert.Equal(["720p", "1080p"], vm.Resolutions);
                Assert.Contains("Custo estimado", vm.EstimateText);
                Assert.Contains("SERÁ ENVIADA", vm.DestinationText);
                Assert.Contains("prov-alfa.exemplo.invalid", vm.DestinationText);
                vm.Duration = 8;
                Assert.Contains("0,64", vm.EstimateText.Replace('.', ',')); // 8 s x 0,08
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Sem_preco_no_catalogo_mostra_preco_nao_confirmado_e_o_envio_fica_bloqueado_pela_regra_do_orcamento()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var baseSession = new Sessao();
                var catalog = baseSession.Fonte.Catalog with
                {
                    Accesses = [.. baseSession.Fonte.Catalog.Accesses.Select(a => a.Id == "acc-video-alfa" ? a with { PricingProfileId = null } : a)],
                };
                var sessao = new Sessao { Fonte = baseSession.Fonte };
                var servico = Servico(true, true, fx, sessao, new Fonte(catalog, baseSession.Fonte.Providers));
                var vm = Vm(servico, fx);
                Assert.Contains("Preço não confirmado", vm.EstimateText);

                var run = vm.AnimateCommand.ExecuteAsync(null);
                Pump(() => run.IsCompleted);
                Assert.Empty(sessao.Dialogs.Disclosures);
                Assert.Equal(0, sessao.Fonte.FakeProvider.Submissions);
                Assert.Contains("preço", vm.Message, StringComparison.OrdinalIgnoreCase);
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Video_na_selecao_so_aceita_imagens_e_explica()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            fx.Editor.Timeline!.Select(fx.BeachClip, false);
            var vm = Vm(Servico(true, true, fx, new Sessao()), fx);
            Assert.False(vm.CanSend);
            Assert.Contains("Só imagens", vm.SelectionText);
        });
    }

    [Fact]
    public void Confirmacao_negada_nao_envia_nada_e_confirmada_envia_so_apos_o_dialogo_com_os_dados_do_pedido()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, assetId, clipId) = SelectImageClip(fx);
            try
            {
                var sessao = new Sessao();
                sessao.Dialogs.ConsentAnswer = false;
                var vm = Vm(Servico(true, true, fx, sessao), fx);
                vm.Prompt = "A câmera avança devagar";
                vm.Duration = 6;
                vm.SelectedResolution = "1080p";

                var negado = vm.AnimateCommand.ExecuteAsync(null);
                Pump(() => negado.IsCompleted);
                Assert.Single(sessao.Dialogs.Disclosures); // o diálogo foi mostrado...
                Assert.Equal(0, sessao.Fonte.FakeProvider.Submissions); // ...e, negado, nada saiu
                Assert.Empty(sessao.Jobs.Load());
                Assert.Contains("Nada foi enviado", vm.Message);

                sessao.Dialogs.ConsentAnswer = true;
                var enviado = vm.AnimateCommand.ExecuteAsync(null);
                Pump(() => enviado.IsCompleted);
                var disclosure = sessao.Dialogs.Disclosures.Last();
                Assert.Equal("prov-alfa.exemplo.invalid", disclosure.DestinationHost);
                Assert.Contains("6 s", disclosure.Purpose);
                Assert.Contains("1080p", disclosure.Purpose);
                Assert.True(disclosure.SendsPrompt);
                Assert.NotNull(disclosure.Estimate);
                Assert.Equal("image/png", Assert.Single(disclosure.Inputs).MediaType);
                Assert.Equal(1, sessao.Fonte.FakeProvider.Submissions);
                var request = sessao.Fonte.FakeProvider.LastRequest!;
                Assert.Equal(CloudCapabilities.ImageToVideo, request.CapabilityId);
                Assert.Equal("6", request.Parameters["duracao"]);
                Assert.Equal("1080p", request.Parameters["resolucao"]);
                Assert.Equal("A câmera avança devagar", request.Parameters["prompt"]);
                Assert.DoesNotContain("imagem", request.Parameters.Keys); // o caminho do arquivo não vai no pedido
                Assert.Equal(Path.GetFileName(path), Assert.Single(request.Inputs).FileName);

                // a tarefa foi registrada com o contexto (só ids, nunca caminho nem prompt)
                var job = Assert.Single(sessao.Jobs.Load());
                Assert.Equal(new AiJobEditContext(AiEditActions.AnimateImage, assetId, clipId, AiEditPlacements.AfterClip), job.EditContext);
                var json = System.Text.Json.JsonSerializer.Serialize(job);
                Assert.DoesNotContain(path, json, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("avança", json, StringComparison.OrdinalIgnoreCase);
                Assert.Single(vm.Tasks);
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Tarefa_pendente_reaparece_depois_de_reiniciar_e_pode_ser_retomada()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var sessao = new Sessao();
                var primeira = Servico(true, true, fx, sessao);
                var vm1 = Vm(primeira, fx);
                var send = vm1.AnimateCommand.ExecuteAsync(null);
                Pump(() => send.IsCompleted);
                vm1.Dispose();

                // "reiniciar": novo serviço e novo view model lendo o mesmo registro e o mesmo provedor
                var segunda = Servico(true, true, fx, sessao);
                var vm2 = Vm(segunda, fx);
                var pendente = Assert.Single(vm2.Tasks);
                Assert.Equal(AiJobStatus.Submitted, pendente.Job.Status);
                Assert.True(pendente.CanCheck);

                var resume = segunda.ResumeAsync();
                Pump(() => resume.IsCompleted);
                var consulta = vm2.CheckCommand.ExecuteAsync(null);
                Pump(() => consulta.IsCompleted);
                Assert.Equal(AiJobStatus.Completed, Assert.Single(segunda.Jobs).Status);
                Assert.Equal(AiJobStatus.Completed, Assert.Single(vm2.Tasks).Job.Status);
                vm2.Dispose();
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Parar_de_esperar_avisa_que_o_provedor_pode_cobrar_e_a_tarefa_pode_ser_descartada()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var sessao = new Sessao();
                var servico = Servico(true, true, fx, sessao);
                var vm = Vm(servico, fx);
                var send = vm.AnimateCommand.ExecuteAsync(null);
                Pump(() => send.IsCompleted);
                var task = Assert.Single(vm.Tasks);
                Assert.True(task.CanCancel);

                var cancel = vm.CancelCommand.ExecuteAsync(task);
                Pump(() => cancel.IsCompleted);
                Assert.Contains("recusou o cancelamento", Assert.Single(vm.Tasks).StatusText);
                var again = vm.CancelCommand.ExecuteAsync(Assert.Single(vm.Tasks)); // segundo clique: desiste de esperar
                Pump(() => again.IsCompleted);
                Assert.Contains("pode concluir e cobrar", vm.Message);
                var stopped = Assert.Single(vm.Tasks);
                Assert.True(stopped.TrackingStopped);
                Assert.False(stopped.CanCancel);
                Assert.True(stopped.CanDiscard);

                var discard = vm.DiscardCommand.ExecuteAsync(stopped);
                Pump(() => discard.IsCompleted);
                Assert.Empty(vm.Tasks);
                Assert.Empty(sessao.Jobs.Load());
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Resultado_importado_entra_logo_depois_do_clipe_original_e_sem_o_clipe_fica_so_na_biblioteca()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, clipId) = SelectImageClip(fx);
            try
            {
                var timeline = fx.Editor.Timeline!;
                var original = timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);
                var result = Guid.NewGuid();
                var origin = new AiOrigin { ProviderId = "prov-alfa", ModelId = "modelo-video", JobId = Guid.NewGuid() };
                timeline.Execute(new AddMediaAssetsCommand([new MediaAsset
                {
                    Id = result, Kind = MediaKind.Video, Name = "animacao.mp4", OriginalPath = path, Duration = MediaTime.FromSeconds(5), Width = 1280, Height = 720, Origin = origin,
                }]));
                var job = new AiJobRecord
                {
                    Id = origin.JobId, ProviderId = "prov-alfa", ModelId = "modelo-video", CapabilityId = CloudCapabilities.ImageToVideo, Status = AiJobStatus.Completed,
                    CreatedAt = DateTimeOffset.Now, UpdatedAt = DateTimeOffset.Now, ProviderTaskId = "t", ResultAssetId = result.ToString(),
                    EditContext = new AiJobEditContext(AiEditActions.AnimateImage, null, clipId, AiEditPlacements.AfterClip),
                };
                var sessao = new Sessao();
                sessao.Jobs.Save([job]);
                var servico = Servico(true, true, fx, sessao);

                var message = servico.InsertAfterSourceClip(job.Id);
                Assert.Contains("logo depois do clipe original", message);
                var placed = timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.MediaAssetId == result && c.Id != clipId);
                Assert.Equal(original.End, placed.Start);
                var untouched = timeline.Sequence.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);
                Assert.Equal(original.Start, untouched.Start);
                Assert.Equal(original.End, untouched.End);
                Assert.Equal(AiJobStatus.Completed, servico.Jobs.Single().Status);

                // clipe de origem que não existe mais: nada é inserido, e a mensagem diz que ficou na biblioteca
                sessao.Jobs.Save([job with { Id = Guid.NewGuid(), EditContext = job.EditContext with { ClipId = Guid.NewGuid() } }]);
                var outra = Servico(true, true, fx, sessao);
                var semClipe = outra.InsertAfterSourceClip(outra.Jobs.Single().Id);
                Assert.Contains("só na biblioteca", semClipe);
            }
            finally { File.Delete(path); }
        });
    }

    [Fact]
    public void Aba_IA_remota_mostra_o_cartao_com_os_controles_e_o_botao_so_ativa_com_tudo_pronto()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _, _) = SelectImageClip(fx);
            try
            {
                var servico = Servico(true, true, fx, new Sessao());
                var vm = new IaRemotaEditorViewModel(servico, fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
                fx.Editor.IaRemota?.Dispose();
                fx.Editor.IaRemota = vm;
                var view = new EditorView { Services = fx.Services, DataContext = fx.Editor };
                var window = new Window { Width = 1600, Height = 1000, Content = view };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                view.MostrarPropriedades(true);
                Dispatcher.UIThread.RunJobs();
                view.FindControl<TabControl>("AbasPropriedades")!.SelectedItem = view.FindControl<TabItem>("AbaIaRemota");
                Dispatcher.UIThread.RunJobs();
                var names = window.GetVisualDescendants().OfType<Control>().Where(c => c.IsEffectivelyVisible).Select(c => AutomationProperties.GetName(c)).ToList();
                Assert.Contains("Modelo para animar a imagem", names);
                Assert.Contains("Prompt de movimento", names);
                Assert.Contains("Resolução do vídeo", names);
                Assert.Contains("Aviso de envio à nuvem", names);
                var botao = window.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Animar esta imagem");
                Assert.True(botao.IsEnabled);
                Ui.Capture(window, "editor-animar-imagem");
                window.Close();
                vm.Dispose();
            }
            finally { File.Delete(path); }
        });
    }
}
