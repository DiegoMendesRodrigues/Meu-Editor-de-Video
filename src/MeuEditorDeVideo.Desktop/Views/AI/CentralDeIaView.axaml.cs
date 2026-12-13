// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Microsoft.Extensions.DependencyInjection;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.Desktop.Views.AI;

/// <summary>Central de IA: seções em abas (Visão geral, Provedores, Catálogo, Comparador, Simulador, Histórico, Tarefas, Configurações).</summary>
public partial class CentralDeIaView : UserControl
{
    public CentralDeIaView()
    {
        InitializeComponent();
        // O botão "Copiar" mora num DataTemplate (sem acesso ao código desta classe): o clique sobe até aqui.
        AddHandler(Button.ClickEvent, CopiarTexto, RoutingStrategies.Bubble);
    }

    private AssistantViewModel? _assistente;

    private void Assistente_Click(object? sender, RoutedEventArgs e)
    {
        if (PainelAssistente.IsVisible) MostrarAssistente(false);
        else MostrarAssistente(true);
    }

    private void Assistente_CloseRequested(object? sender, EventArgs e) => MostrarAssistente(false);

    /// <summary>Abre ou fecha o assistente virtual na lateral direita da Central; a conversa continua ao reabrir.</summary>
    public void MostrarAssistente(bool mostrar)
    {
        if (mostrar == PainelAssistente.IsVisible) return;
        if (mostrar)
        {
            if (_assistente is null && App.ServicesOrNull is { } services)
            {
                var catalogo = ActivatorUtilities.CreateInstance<ModelCatalogViewModel>(services);
                _assistente = ActivatorUtilities.CreateInstance<AssistantViewModel>(services, catalogo);
                _assistente.OpenSectionRequested += (_, section) => HelpWindow.ShowFor(TopLevel.GetTopLevel(this) as Window, section.ManualTopic ?? section.Title);
                Assistente.DataContext = _assistente;
            }
            PainelAssistente.IsVisible = true;
            Assistente.FocusQuestion();
        }
        else
        {
            PainelAssistente.IsVisible = false;
            _assistente?.Suspend();
        }
    }

    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _assistente?.Suspend();
    }

    private async void CopiarTexto(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Button { Name: "CopiarTexto", DataContext: VisualizadorDeTestes viewer }) return;
        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(viewer.Text);
    }
}
