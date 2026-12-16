// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.Services;

/// <summary>Uma linha do resumo das teclas da gravação de tela.</summary>
/// <param name="ActionId">Id da ação em <see cref="ShortcutCatalog"/>.</param>
/// <param name="Name">O que a tecla faz.</param>
/// <param name="Keys">Tecla em vigor ("F10", "Ctrl+Alt", "(sem atalho)").</param>
/// <param name="Note">Explicação curta de como usar; vazia se não há.</param>
public sealed record RecordingShortcutLine(string ActionId, string Name, string Keys, string Note)
{
    /// <summary>Frase única, no formato lido por leitores de tela: "Parar a gravação: F10. Pressione…".</summary>
    public string Sentence => string.IsNullOrEmpty(Note) ? $"{Translator.T(Name)}: {Translator.T(Keys)}." : $"{Translator.T(Name)}: {Translator.T(Keys)}. {Translator.T(Note)}";
}

/// <summary>
/// Resumo das teclas de atalho da gravação de tela, mostrado antes de gravar: parar (F10, fixa) e o zoom (configurável
/// em Configurações › Atalhos). As teclas vêm do <see cref="ShortcutService"/>.
/// </summary>
public static class RecordingShortcutsSummary
{
    public static IReadOnlyList<RecordingShortcutLine> Build(ShortcutService? shortcuts, bool globalAvailable, bool zoomSupported)
    {
        var stop = ShortcutCatalog.Fixed.First(a => a.Id == ShortcutCatalog.StopRecording);
        var stopKeys = KeyChord.TryParse(stop.Defaults[0], out var stopChord) ? stopChord.Display : stop.Defaults[0];
        // Sem o serviço (testes, telas sem configurações) vale o padrão do catálogo.
        var zoomChords = shortcuts?.ChordsFor(ShortcutCatalog.RecordingZoom) ?? ShortcutService.Resolve(new Dictionary<string, string>())[ShortcutCatalog.RecordingZoom];
        var zoomKeys = zoomChords.Count > 0 ? zoomChords[0].Display : "(sem atalho)";

        var stopNote = globalAvailable
            ? "Vale com o programa minimizado."
            : "Neste sistema só vale com a janela do programa em primeiro plano; ou clique em Parar.";
        string zoomNote;
        if (!zoomSupported) zoomNote = "O zoom ainda não está disponível neste sistema.";
        else if (zoomChords.Count == 0) zoomNote = "Defina uma tecla em Configurações › Atalhos.";
        else if (!globalAvailable) zoomNote = "Neste sistema só vale com a janela do programa em primeiro plano.";
        else if (zoomChords.Count > 0 && zoomChords[0].IsModifierOnly)
            zoomNote = "Aperte e solte, sem outra tecla no meio: amplia 25 %, dobra o cursor e segue o mouse. De novo, volta ao normal.";
        else
            zoomNote = "Amplia 25 %, dobra o cursor e segue o mouse. De novo, volta ao normal.";

        return
        [
            new(ShortcutCatalog.StopRecording, "Parar a gravação", stopKeys, stopNote),
            new(ShortcutCatalog.RecordingZoom, "Ligar ou desligar o zoom", zoomKeys, zoomNote),
        ];
    }
}
