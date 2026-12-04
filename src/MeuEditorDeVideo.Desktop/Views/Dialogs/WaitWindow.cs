// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace MeuEditorDeVideo.Desktop.Views.Dialogs;

/// <summary>
/// Janela só com uma mensagem de espera ("Aguarde a instalação…"), sem botões: quem a abriu a fecha com
/// <see cref="Finish"/> quando o trabalho termina. O usuário não consegue fechá-la antes.
/// </summary>
public sealed class WaitWindow : Window
{
    private bool _finished;

    public WaitWindow(string title, string message)
    {
        Title = title;
        SizeToContent = SizeToContent.WidthAndHeight;
        CanResize = false;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        MinWidth = 300;
        this[!BackgroundProperty] = this.GetResourceObservable("Med.WindowBackground").ToBinding();
        var text = new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            HorizontalAlignment = HorizontalAlignment.Center,
            MaxWidth = 420,
        };
        AutomationProperties.SetName(text, message);
        Content = new Border { Padding = new Thickness(36, 30), Child = text };
        // Sem botão nem X: só fecha por Finish.
        Closing += (_, e) =>
        {
            if (!_finished) e.Cancel = true;
        };
    }

    /// <summary>Fecha a janela (o trabalho terminou).</summary>
    public void Finish()
    {
        _finished = true;
        Close();
    }
}
