// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Controls;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Central de IA (provedor falso): nuvem desligada, consentimento negado, offline, temas e janela de consentimento.</summary>
public class CentralDeIaViewTests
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

    private sealed record Setup(Window Window, CentralDeIaViewModel Page, CentralDeIaFonteDeTeste Fonte, FakeDialogService Dialogs, DialogsFakes.MemorySettings Settings);

    private static T Run<T>(Func<Setup, T> body, bool cloud = false, bool key = false, bool consent = false, bool offline = false) => Ui.Run(() =>
    {
        var fonte = new CentralDeIaFonteDeTeste { };
        fonte.FakeProvider.Offline = offline;
        var settings = new DialogsFakes.MemorySettings(new AppSettings
        {
            CloudAi = new CloudAiSettings { Enabled = cloud, EnabledProviders = cloud ? ["prov-alfa", "prov-beta"] : [] },
        });
        var secrets = new MemorySecrets();
        if (key) secrets.Save(new SecretKey("prov-alfa"), "x");
        var dialogs = new FakeDialogService { ConsentAnswer = consent };
        var page = new CentralDeIaViewModel(new CentralDeIaServico(fonte, settings, dialogs, secrets), new NoNavigation());
        var window = new Window { Width = 1280, Height = 800, Content = new CentralDeIaView { DataContext = page } };
        page.OnNavigatedTo();
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            return body(new Setup(window, page, fonte, dialogs, settings));
        }
        finally
        {
            page.OnNavigatedFrom();
            window.Close();
        }
    });

    private static List<string> Texts(Control root) =>
        [.. root.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible && !string.IsNullOrEmpty(t.Text)).Select(t => t.Text!)];

    private static Button ButtonNamed(Control root, string name) =>
        root.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == name);

    /// <summary>Cada campo do formulário desenha o painel de arquivo e esconde nos que não são de arquivo: vale o botão visível.</summary>
    private static Button VisibleButtonNamed(Control root, string name) =>
        root.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == name && b.IsEffectivelyVisible);

    private static void Show(Setup s, SecaoCentralDeIaViewModel section)
    {
        s.Page.Show(section);
        Dispatcher.UIThread.RunJobs();
    }

    private static void SelectVideoAlfa(Setup s)
    {
        Show(s, s.Page.Catalog);
        s.Page.Catalog.SelectedShow = s.Page.Catalog.ShowOptions[0];
        s.Page.Catalog.SelectedRow = s.Page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        s.Page.Catalog.Detail!.SelectedAccess = s.Page.Catalog.Detail.Row.Accesses.Single(a => a.Info.Provider.Id == "prov-alfa");
        Dispatcher.UIThread.RunJobs();
        var form = s.Page.Catalog.Detail.Form!;
        form.Fields.Single(f => f.Name == "prompt").Value = "Uma praia ao amanhecer";
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Comparador_alinha_as_colunas_de_todas_as_linhas_mesmo_quando_so_uma_tem_o_selo_de_menor_preco()
    {
        Run(s =>
        {
            Show(s, s.Page.Comparer);
            s.Window.Show();
            Dispatcher.UIThread.RunJobs();
            // Cada linha é um Grid de quatro colunas: a posição do provedor e a do preço têm de ser as mesmas em todas elas.
            var linhas = s.Window.GetVisualDescendants().OfType<Grid>().Where(g => g.IsEffectivelyVisible && g.ColumnDefinitions.Count == 4 && g.Children.Count == 4).ToList();
            Assert.True(linhas.Count >= 2, "o comparador precisa ter ao menos duas linhas");
            foreach (var coluna in new[] { 1, 2 })
            {
                var posicoes = linhas.Select(g => g.Children[coluna].TranslatePoint(default, s.Window)!.Value.X).Distinct().Count();
                Assert.Equal(1, posicoes);
            }
            return 0;
        });
    }

    [Fact]
    public void Provedores_mostram_sempre_quatro_cartoes_por_linha_ocupando_a_largura_toda()
    {
        Run(s =>
        {
            foreach (var largura in new[] { 1000d, 1400d, 1900d })
            {
                s.Window.Width = largura;
                Show(s, s.Page.Providers);
                s.Window.Show();
                Dispatcher.UIThread.RunJobs();
                var painel = s.Window.GetVisualDescendants().OfType<ColunasIguaisPanel>().Single();
                var cartoes = painel.Children.OfType<Control>().ToList();
                Assert.True(cartoes.Count >= 2, "são precisos ao menos dois provedores");
                // Cada coluna mede um quarto da largura (menos o espaço entre elas), qualquer que seja a largura da janela, e os cartões
                // da primeira linha ficam lado a lado, na mesma altura.
                var esperada = (painel.Bounds.Width - 3 * painel.Spacing) / 4;
                Assert.All(cartoes, c => Assert.InRange(c.Bounds.Width, esperada - 1, esperada + 1));
                Assert.Single(cartoes.Select(c => Math.Round(c.Bounds.Y)).Distinct());
                Assert.InRange(cartoes[1].Bounds.X - cartoes[0].Bounds.Right, painel.Spacing - 1, painel.Spacing + 1);
            }
            return 0;
        });
    }

    [Fact]
    public void Comparador_destaca_a_linha_sob_o_mouse()
    {
        Run(s =>
        {
            Show(s, s.Page.Comparer);
            s.Window.Show();
            Dispatcher.UIThread.RunJobs();
            var linhas = s.Window.GetVisualDescendants().OfType<Border>().Where(b => b.Classes.Contains("ia-row") && b.IsEffectivelyVisible).ToList();
            Assert.True(linhas.Count >= 2, "o comparador precisa ter ao menos duas linhas");

            var linha = linhas[0];
            var antes = (linha.Background as ISolidColorBrush)?.Color;
            ((IPseudoClasses)linha.Classes).Set(":pointerover", true); // o mesmo estado que o mouse produz
            Dispatcher.UIThread.RunJobs();
            var sobMouse = (linha.Background as ISolidColorBrush)?.Color;

            Assert.NotNull(sobMouse);
            Assert.NotEqual(antes, sobMouse);
            Assert.NotEqual(Colors.Transparent, sobMouse); // só a linha sob o mouse é destacada
            Assert.Equal(antes, (linhas[1].Background as ISolidColorBrush)?.Color);
            return 0;
        });
    }

    [Fact]
    public void Nuvem_desligada_mostra_o_estado_o_aviso_de_assinaturas_e_bloqueia_o_envio()
    {
        Run(s =>
        {
            Assert.Contains("Nuvem desligada", Texts(s.Window));
            Assert.Contains(Texts(s.Window), t => t.Contains("Dados de teste"));
            Assert.Contains(Texts(s.Window), t => t.Contains("Processado localmente") || t.Contains("local"));

            Show(s, s.Page.Providers);
            Assert.Contains(Texts(s.Window), t => t.Contains("ChatGPT Plus") && t.Contains("Claude Pro"));
            Assert.Contains("Aguardando validação", Texts(s.Window));

            SelectVideoAlfa(s);
            var send = ButtonNamed(s.Window, "Gerar vídeo");
            Assert.False(send.IsEnabled);
            Assert.Contains(Texts(s.Window), t => t.Contains("desligada"));
            // o selo "Enviado ao provedor" saiu do detalhe; o acesso aparece na caixa de seleção como "Provedor - valor"
            Assert.DoesNotContain("Enviado ao provedor Provedor Alfa (fictício)", Texts(s.Window));
            Assert.Contains(Texts(s.Window), t => t.StartsWith("Provedor Alfa (fictício) - ", StringComparison.Ordinal));
            Assert.Equal(0, s.Fonte.FakeProvider.Submissions);
            Assert.Empty(s.Dialogs.Disclosures);
            return 0;
        });
    }

    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4, 5, 6, 7, 8];

    [Fact]
    public void Campo_de_arquivo_mostra_os_botoes_escolhe_pelo_seletor_com_filtro_de_imagem_e_limpa()
    {
        var path = Path.Combine(Path.GetTempPath(), "med-teste-" + Guid.NewGuid().ToString("N") + ".png");
        File.WriteAllBytes(path, PngBytes);
        try
        {
            Run(s =>
            {
                SelectVideoAlfa(s);
                var choose = VisibleButtonNamed(s.Window, "Escolher arquivo");
                var clear = VisibleButtonNamed(s.Window, "Limpar arquivos");
                Assert.True(choose.IsEffectivelyVisible);
                Assert.False(clear.IsEnabled); // nada escolhido ainda
                Assert.Contains("Nenhum arquivo escolhido", Texts(s.Window));
                Assert.Contains(Texts(s.Window), t => t.Contains("Um arquivo de imagem do computador"));

                s.Dialogs.PickedFiles.Add(path);
                choose.Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();

                Assert.Contains("*.png", Assert.Single(s.Dialogs.PickFilesFilters)); // o seletor só mostra imagens
                Assert.DoesNotContain("*.mp4", s.Dialogs.PickFilesFilters[0]);
                Assert.Contains(Path.GetFileName(path), Texts(s.Window));
                Assert.DoesNotContain(Texts(s.Window), t => t.Contains(Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar))); // a pasta não aparece
                Assert.True(clear.IsEnabled);

                clear.Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();
                Assert.Contains("Nenhum arquivo escolhido", Texts(s.Window));
                Assert.False(clear.IsEnabled);
                return 0;
            }, cloud: true, key: true);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Arquivo_escolhido_chega_ao_provedor_e_o_consentimento_mostra_so_nome_tipo_e_tamanho()
    {
        var path = Path.Combine(Path.GetTempPath(), "med-teste-" + Guid.NewGuid().ToString("N") + ".png");
        File.WriteAllBytes(path, PngBytes);
        try
        {
            Run(s =>
            {
                SelectVideoAlfa(s);
                s.Dialogs.PickedFiles.Add(path);
                VisibleButtonNamed(s.Window, "Escolher arquivo").Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();

                ButtonNamed(s.Window, "Gerar vídeo").Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();

                var input = Assert.Single(Assert.Single(s.Dialogs.Disclosures).Inputs);
                Assert.Contains(Path.GetFileName(path), input.Description);
                Assert.DoesNotContain(Path.GetDirectoryName(path)!, input.Description);
                Assert.Equal("image/png", input.MediaType);
                Assert.Equal(PngBytes.Length, input.SizeBytes);
                var sent = Assert.Single(s.Fonte.FakeProvider.LastRequest!.Inputs);
                Assert.Equal(Path.GetFileName(path), sent.FileName);
                Assert.False(s.Fonte.FakeProvider.LastRequest.Parameters.ContainsKey("imagem")); // o caminho não vai ao provedor
                return 0;
            }, cloud: true, key: true, consent: true);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Arquivo_renomeado_e_recusado_na_tela_antes_do_consentimento()
    {
        var path = Path.Combine(Path.GetTempPath(), "med-teste-" + Guid.NewGuid().ToString("N") + ".png");
        File.WriteAllText(path, "isto nao e uma imagem");
        try
        {
            Run(s =>
            {
                SelectVideoAlfa(s);
                s.Dialogs.PickedFiles.Add(path);
                VisibleButtonNamed(s.Window, "Escolher arquivo").Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();
                ButtonNamed(s.Window, "Gerar vídeo").Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();

                Assert.Empty(s.Dialogs.Disclosures);
                Assert.Equal(0, s.Fonte.FakeProvider.Submissions);
                Assert.Contains(Texts(s.Window), t => t.Contains("não corresponde ao tipo"));
                return 0;
            }, cloud: true, key: true, consent: true);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Consentimento_negado_nada_e_enviado_e_a_tela_diz()
    {
        Run(s =>
        {
            SelectVideoAlfa(s);
            ButtonNamed(s.Window, "Gerar vídeo").Command!.Execute(null);
            Dispatcher.UIThread.RunJobs();

            Assert.Single(s.Dialogs.Disclosures);
            Assert.Equal(0, s.Fonte.FakeProvider.Submissions);
            Assert.Contains(Texts(s.Window), t => t.Contains("Nada foi enviado ao provedor"));
            Assert.Empty(s.Page.Jobs.Items);
            return 0;
        }, cloud: true, key: true, consent: false);
    }

    [Fact]
    public void Consentimento_concedido_envia_e_a_tarefa_aparece()
    {
        Run(s =>
        {
            SelectVideoAlfa(s);
            ButtonNamed(s.Window, "Gerar vídeo").Command!.Execute(null);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(1, s.Fonte.FakeProvider.Submissions);
            Assert.Contains("Enviado ao provedor Provedor Alfa (fictício).", Texts(s.Window));
            Show(s, s.Page.Jobs);
            Assert.Contains("Enviada ao provedor", Texts(s.Window));
            return 0;
        }, cloud: true, key: true, consent: true);
    }

    [Fact]
    public void Offline_o_envio_falha_sem_cobranca_e_a_central_continua_utilizavel()
    {
        Run(s =>
        {
            SelectVideoAlfa(s);
            ButtonNamed(s.Window, "Gerar vídeo").Command!.Execute(null);
            Dispatcher.UIThread.RunJobs();

            Assert.Contains(Texts(s.Window), t => t.Contains("Sem conexão com a internet"));
            Assert.Empty(s.Page.History.Entries);
            Show(s, s.Page.Jobs);
            Assert.Contains("Falhou", Texts(s.Window));
            Show(s, s.Page.Overview);
            Assert.Contains("Nuvem ligada", Texts(s.Window));
            return 0;
        }, cloud: true, key: true, consent: true, offline: true);
    }

    [Fact]
    public void Todas_as_secoes_desenham_nos_temas_escuro_e_claro()
    {
        var paths = Run(s =>
        {
            var list = new List<string>();
            foreach (var theme in new[] { ThemeVariant.Dark, ThemeVariant.Light })
            {
                Avalonia.Application.Current!.RequestedThemeVariant = theme;
                foreach (var section in s.Page.Sections)
                {
                    if (section == s.Page.Catalog) SelectVideoAlfa(s);
                    else Show(s, section);
                    Assert.Contains(section.Title, Texts(s.Window));
                    list.Add(Ui.Capture(s.Window, $"central-ia-{theme.Key.ToString()!.ToLowerInvariant()}-{section.Title.ToLowerInvariant().Replace(' ', '-')}"));
                }
            }
            Avalonia.Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
            return list;
        }, cloud: true, key: true);
        Assert.All(paths, p => Assert.True(new FileInfo(p).Length > 3000, p));
    }

    [Fact]
    public void Janela_de_consentimento_mostra_destino_e_nao_enviar_e_o_padrao()
    {
        Ui.Run(() =>
        {
            var disclosure = new AiDataDisclosure
            {
                ProviderId = "prov-alfa", ProviderName = "Provedor Alfa (fictício)", ModelName = "Vídeo Exemplo 1", DestinationHost = "prov-alfa.exemplo.invalid",
                Purpose = "Gerar vídeo", SendsPrompt = true, Inputs = [new AiInputDisclosure("imagem: quadro-12", "image", 2048)],
                RetentionNotice = "Retenção desconhecida.", BillingNotice = "Cobrança pelo provedor.",
                Estimate = new CloudCostEstimate(0.4m, 0.4m, 0.48m, "USD", true, [], DateTimeOffset.Now),
            };
            var window = new ConsentimentoIaWindow(disclosure);
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var texts = Texts(window);
            Assert.Contains("Enviado ao provedor Provedor Alfa (fictício)", texts);
            Assert.Contains(texts, t => t.Contains("prov-alfa.exemplo.invalid"));
            Assert.Contains(texts, t => t.Contains("quadro-12"));
            Assert.False(window.Granted);
            Assert.True(ButtonNamed(window, "Não enviar").IsCancel);
            window.Close();
            Assert.False(window.Granted);
        });
    }
}
