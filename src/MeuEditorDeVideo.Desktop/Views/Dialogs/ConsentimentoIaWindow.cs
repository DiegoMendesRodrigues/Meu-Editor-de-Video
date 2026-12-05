// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.Desktop.Views.Dialogs;

/// <summary>
/// Consentimento antes de enviar algo a um provedor de IA na nuvem: o que sai, para onde, por quê e quanto custa. "Não enviar"
/// é o padrão (Enter e Esc); fechar a janela também nega.
/// </summary>
public sealed class ConsentimentoIaWindow : Window
{
    public ConsentimentoIaWindow(AiDataDisclosure disclosure)
    {
        Disclosure = disclosure;
        DialogParts.Setup(this, "Enviar ao provedor de IA?", 520);

        var body = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
        var badge = new Border
        {
            CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 4), Margin = new Thickness(0, 0, 0, 10), HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock { Text = OrigemSelo.Cloud(disclosure.ProviderName).Text, FontWeight = FontWeight.SemiBold },
        };
        badge[!Border.BackgroundProperty] = this.GetResourceObservable("Med.Accent").ToBinding();
        AutomationProperties.SetName(badge, OrigemSelo.Cloud(disclosure.ProviderName).Text);
        body.Children.Add(badge);

        body.Children.Add(DialogParts.Label(this, $"Finalidade: {disclosure.Purpose}", 0, 6));
        body.Children.Add(DialogParts.Label(this, $"Modelo: {disclosure.ModelName}", 0, 6));
        body.Children.Add(DialogParts.Label(this, $"Destino: {disclosure.DestinationHost}", 0, 6));
        body.Children.Add(DialogParts.Label(this, disclosure.SendsPrompt ? "Será enviado o texto que você escreveu (prompt)." : "Nenhum texto será enviado.", 0, 6));
        if (disclosure.Inputs.Count > 0)
        {
            body.Children.Add(DialogParts.Label(this, "Arquivos que serão enviados:", 4, 2));
            foreach (var input in disclosure.Inputs) body.Children.Add(DialogParts.Label(this, $"• {input.Description} ({input.MediaType})", 0, 2));
        }
        else body.Children.Add(DialogParts.Label(this, "Nenhuma imagem, vídeo ou áudio será enviado.", 0, 6));

        if (disclosure.Estimate is { Expected: { } expected } estimate)
            body.Children.Add(DialogParts.Label(this, $"Custo estimado: {CentralDeIaTexto.Money(expected, estimate.Currency)} (aproximado).", 4, 6));
        else
            body.Children.Add(DialogParts.Label(this, "Custo estimado: desconhecido.", 4, 6));
        if (disclosure.BillingNotice.Length > 0) body.Children.Add(Muted(disclosure.BillingNotice));
        if (disclosure.RetentionNotice.Length > 0) body.Children.Add(Muted(disclosure.RetentionNotice));
        if (disclosure.PrivacyUrl is { } privacy) body.Children.Add(Muted($"Privacidade do provedor: {privacy}"));
        if (disclosure.TermsUrl is { } terms) body.Children.Add(Muted($"Termos do provedor: {terms}"));

        var scroll = new ScrollViewer { Content = body, MaxHeight = 360, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };

        var send = new Button { Content = "Enviar", MinWidth = 96, Margin = new Thickness(0, 0, 8, 0) };
        AutomationProperties.SetName(send, "Enviar ao provedor");
        send.Click += (_, _) =>
        {
            Granted = true;
            Close(true);
        };
        var deny = DialogParts.Accent("Não enviar", 110);
        deny.IsCancel = true;
        AutomationProperties.SetName(deny, "Não enviar");
        deny.Click += (_, _) => Close(false);

        var root = new DockPanel { Margin = new Thickness(16) };
        var buttons = DialogParts.Buttons(send, deny);
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(scroll);
        Content = root;
        Opened += (_, _) => deny.Focus();
    }

    public AiDataDisclosure Disclosure { get; }

    /// <summary>Verdadeiro só se o usuário clicou em Enviar.</summary>
    public bool Granted { get; private set; }

    private TextBlock Muted(string text)
    {
        var t = DialogParts.Label(this, text, 0, 4);
        t.FontSize = 11;
        t[!TextBlock.ForegroundProperty] = this.GetResourceObservable("Med.TextMuted").ToBinding();
        return t;
    }
}
