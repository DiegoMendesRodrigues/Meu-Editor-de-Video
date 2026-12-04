// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Interactivity;
using MeuEditorDeVideo.Desktop.Services;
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
        // Idioma instalado: a janela fecha e quem a abriu aplica o idioma (ver SettingsWindow).
        viewModel.LanguageInstalled += (_, _) => Close(true);
        Opened += async (_, _) => await viewModel.RefreshAsync();
        Closing += (_, e) =>
        {
            if (!viewModel.IsBusy) return;
            var answer = DialogService.Message(Translator.T("Idiomas do Meu Editor de Vídeos"), Translator.T("A instalação está em andamento. Cancelar e fechar?"),
                MessageKind.Question, ["Sim", "Não"], defaultIndex: 1, cancelIndex: 1);
            if (answer == 0) viewModel.CancelCommand.Execute(null);
            else e.Cancel = true;
        };
        Closed += (_, _) => viewModel.Dispose();
    }

    public LanguagePacksViewModel? ViewModel { get; }

    private void Fechar_Click(object? sender, RoutedEventArgs e) => Close();
}
