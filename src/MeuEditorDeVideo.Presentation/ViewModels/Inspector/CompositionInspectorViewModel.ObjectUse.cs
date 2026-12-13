// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

// Atalhos de uso do objeto: combinam as opções que a máscara já tem (Inverter e Máscara de cor) com um efeito, em uma só edição.
public sealed partial class CompositionInspectorViewModel
{
    /// <summary>O que o último atalho fez e qual é o próximo passo.</summary>
    [ObservableProperty] public partial string ObjectUseStatus { get; set; } = "";

    /// <summary>
    /// Atalhos para a máscara selecionada: "color" (cor só no objeto), "background-blur" (desfocar o fundo), "background-gray" (fundo em
    /// preto e branco) e "isolate" (só o objeto, sem fundo). Os efeitos da pilha do clipe passam a valer só dentro (ou fora) da máscara.
    /// </summary>
    [RelayCommand]
    private void ApplyObjectUse(string kind)
    {
        if (SelectedMask is null) return;
        (bool EffectsOnly, bool Invert, string? Effect, string Description, string Status) plan = kind switch
        {
            "color" => (true, false, null, "Cor só no objeto",
                "Pronto: os efeitos e a correção de cor deste clipe agora valem só no objeto. Escolha um efeito ou uma cor nas abas Cor ou Efeitos."),
            "background-blur" => (true, true, EffectCatalog.Blur, "Desfocar o fundo",
                "Fundo desfocado. Ajuste a intensidade do desfoque na aba Efeitos."),
            "background-gray" => (true, true, EffectCatalog.Grayscale, "Fundo em preto e branco",
                "Fundo em preto e branco; o objeto mantém as cores."),
            "isolate" => (false, false, null, "Isolar o objeto",
                "Só o objeto aparece; o resto do quadro fica transparente (ou mostra a trilha de baixo)."),
            _ => default,
        };
        if (plan.Description is null) return;
        UpdateClip(c =>
        {
            c = WithMask(c, m => m with { EffectsOnly = plan.EffectsOnly, Invert = plan.Invert, Enabled = true });
            return plan.Effect is null ? c : c with { Effects = c.Effects.Add(EffectCatalog.Create(plan.Effect)) };
        }, plan.Description);
        ObjectUseStatus = Translator.T(plan.Status);
    }
}
