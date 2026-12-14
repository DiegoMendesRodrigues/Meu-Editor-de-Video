// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Presentation.Services;

/// <summary>
/// Estado da tela de edição que precisa sobreviver à troca de página (ex.: ir à Central de IA e voltar recria o editor e seus
/// view models). Só o usuário muda o que está aqui: painel de Propriedades, modo do layout, zoom e régua do monitor e os valores
/// digitados nos formulários de IA. Vive só na memória, enquanto o programa está aberto.
/// </summary>
public sealed class EditorUiState
{
    /// <summary>Painel de Propriedades (lado direito) aberto.</summary>
    public bool PropertiesPanelOpen { get; set; }

    /// <summary>Largura do painel quando aberto (0 = a padrão).</summary>
    public double PropertiesPanelWidth { get; set; }

    /// <summary>Aba aberta no painel de Propriedades.</summary>
    public int PropertiesTabIndex { get; set; }

    /// <summary>Modo do layout: "Padrao", "LinhaDoTempo" ou "Video".</summary>
    public string LayoutMode { get; set; } = "Padrao";

    /// <summary>Zoom do vídeo no monitor (0 = ajustar à janela; senão, a escala, como 1 para 100%).</summary>
    public double VideoZoom { get; set; }

    /// <summary>Régua em pixels do monitor ligada.</summary>
    public bool RulerOn { get; set; }

    /// <summary>Formulário "IA remota" do editor: o que estava escolhido e digitado.</summary>
    public RemoteFormDraft? RemoteForm { get; set; }

    /// <summary>Card "Animar esta imagem": o que estava escolhido e digitado.</summary>
    public AnimateDraft? Animate { get; set; }
}

/// <summary>Modelo, acesso e valores dos campos do formulário de IA remota (campo por nome).</summary>
public sealed record RemoteFormDraft(string? ModelId, string? AccessId, IReadOnlyDictionary<string, string> Values);

/// <summary>Valores do card "Animar esta imagem".</summary>
public sealed record AnimateDraft(string? AccessId, string? Region, string Prompt, int Duration, string? Resolution);
