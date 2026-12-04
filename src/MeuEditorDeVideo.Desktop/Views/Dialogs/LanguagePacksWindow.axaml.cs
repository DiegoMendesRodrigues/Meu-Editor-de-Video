// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MeuEditorDeVideo.Presentation.ViewModels;

namespace MeuEditorDeVideo.Desktop.Views.Dialogs;

/// <summary>Janela "Idiomas do Meu Editor de Vídeos": instala idiomas publicados no site (Configurações › Instalar um novo idioma).</summary>
public partial class LanguagePacksWindow : Window
{
    public LanguagePacksWindow() { InitializeComponent(); }

    public LanguagePacksWindow(LanguagePacksViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        ViewModel = viewModel;
        // Idioma instalado: a janela fecha e quem a abriu aplica o idioma (ver SettingsWindow). Fecha na vez seguinte da
        // interface, depois que a janela de espera já fechou.
        viewModel.LanguageInstalled += (_, _) => Dispatcher.UIThread.Post(() => Close(true));
        // Enquanto instala, só a mensagem "Aguarde a instalação…", que fecha sozinha ao terminar.
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(LanguagePacksViewModel.IsInstalling)) return;
            if (viewModel.IsInstalling)
                // Depois que a instalação sai do ponto em que mudou a propriedade (a janela modal trava até fechar).
                Dispatcher.UIThread.Post(() =>
                {
                    if (!viewModel.IsInstalling || _wait is not null) return;
                    _wait = new WaitWindow(Translator.T("Instalar um novo idioma"), viewModel.WaitMessage);
                    LastWaitMessage = viewModel.WaitMessage;
                    DialogShow.Modal(_wait, this);
                    _wait = null;
                });
            else
            {
                _wait?.Finish();
            }
        };
        Opened += async (_, _) => await viewModel.RefreshAsync();
        // A janela de espera cobre a instalação; mesmo assim, nada fecha esta janela no meio dela.
        Closing += (_, e) =>
        {
            if (viewModel.IsInstalling) e.Cancel = true;
        };
        Closed += (_, _) => viewModel.Dispose();
    }

    private WaitWindow? _wait;

    /// <summary>Mensagem da última janela de espera aberta (null se nunca abriu): para os testes.</summary>
    public string? LastWaitMessage { get; private set; }

    public LanguagePacksViewModel? ViewModel { get; }

    private void Fechar_Click(object? sender, RoutedEventArgs e) => Close();
}
