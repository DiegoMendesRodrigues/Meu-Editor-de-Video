// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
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

    private async void CopiarTexto(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Button { Name: "CopiarTexto", DataContext: VisualizadorDeTestes viewer }) return;
        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(viewer.Text);
    }
}
