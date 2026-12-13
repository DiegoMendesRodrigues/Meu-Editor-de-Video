// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.Input;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;

namespace MeuEditorDeVideo.UnitTests.Application;

/// <summary>Atalho do zoom da gravação de tela (gravacao.zoom): combinação só de modificadores, catálogo, resumo e captura.</summary>
public class RecordingZoomShortcutTests
{
    [Fact]
    public void Ctrl_Alt_sem_tecla_e_lido_e_escrito_como_combinacao_de_modificadores()
    {
        Assert.True(KeyChord.TryParse("Ctrl+Alt", out var chord));
        Assert.Equal(MedKey.None, chord.Key);
        Assert.Equal(MedModifiers.Control | MedModifiers.Alt, chord.Modifiers);
        Assert.True(chord.IsModifierOnly);
        Assert.Equal("Ctrl+Alt", chord.ToString());
        Assert.Equal("Ctrl+Alt", chord.Display);
        Assert.False(KeyChord.TryParse("Ctrl+Banana", out _));
        Assert.True(KeyChord.TryParse("Ctrl+Shift+S", out var normal));
        Assert.False(normal.IsModifierOnly);
    }

    [Fact]
    public void O_catalogo_tem_o_zoom_com_padrao_Ctrl_Alt_e_sem_conflito()
    {
        var action = ShortcutCatalog.Find(ShortcutCatalog.RecordingZoom)!;
        Assert.Equal("gravacao.zoom", action.Id);
        Assert.Equal("Ctrl+Alt", action.Defaults.Single());
        Assert.Empty(ShortcutService.Conflicts(ShortcutService.Resolve(new Dictionary<string, string>())));
        Assert.Equal("Ctrl+Alt", new ShortcutService().Display(ShortcutCatalog.RecordingZoom));
    }

    [Fact]
    public void Resumo_mostra_F10_e_o_zoom_com_as_teclas_em_vigor()
    {
        var padrao = RecordingShortcutsSummary.Build(new ShortcutService(), globalAvailable: true, zoomSupported: true);
        Assert.Equal(["F10", "Ctrl+Alt"], padrao.Select(l => l.Keys));
        Assert.Contains("sem outra tecla", padrao[1].Note);
        Assert.Equal("Ligar ou desligar o zoom: Ctrl+Alt. " + padrao[1].Note, padrao[1].Sentence);

        var settings = new FakeSettings(new Dictionary<string, string> { [ShortcutCatalog.RecordingZoom] = "Ctrl+Shift+Z" });
        var custom = RecordingShortcutsSummary.Build(new ShortcutService(settings), true, true);
        Assert.Equal("Ctrl+Shift+Z", custom[1].Keys);
        Assert.DoesNotContain("sem outra tecla", custom[1].Note);

        var none = RecordingShortcutsSummary.Build(new ShortcutService(new FakeSettings(new Dictionary<string, string> { [ShortcutCatalog.RecordingZoom] = "" })), true, true);
        Assert.Equal("(sem atalho)", none[1].Keys);
    }

    [Fact]
    public void Resumo_avisa_quando_nao_ha_atalho_global_ou_zoom()
    {
        var semGlobal = RecordingShortcutsSummary.Build(new ShortcutService(), globalAvailable: false, zoomSupported: true);
        Assert.Contains("primeiro plano", semGlobal[0].Note);
        Assert.Contains("primeiro plano", semGlobal[1].Note);
        var semZoom = RecordingShortcutsSummary.Build(new ShortcutService(), true, zoomSupported: false);
        Assert.Contains("não está disponível", semZoom[1].Note);
    }

    [Fact]
    public void Configuracoes_aceitam_modificadores_so_no_atalho_do_zoom()
    {
        var zoom = new ShortcutItemViewModel(ShortcutCatalog.Find(ShortcutCatalog.RecordingZoom)!, owner: null!);
        Assert.True(zoom.AcceptsModifierOnly);
        var marker = new ShortcutItemViewModel(ShortcutCatalog.Find(ShortcutCatalog.Marker)!, owner: null!);
        Assert.False(marker.AcceptsModifierOnly);
        marker.Assign(new KeyChord(MedKey.None, MedModifiers.Control | MedModifiers.Alt));
        Assert.Null(marker.Override);
    }

    [Fact]
    public void Captura_de_so_modificadores_vale_ao_soltar_sem_outra_tecla()
    {
        var capture = new ModifierOnlyCapture();
        capture.KeyDown(MedKey.LeftCtrl, MedModifiers.Control);
        capture.KeyDown(MedKey.LeftAlt, MedModifiers.Control | MedModifiers.Alt);
        var chord = capture.KeyUp(MedKey.LeftAlt);
        Assert.Equal(new KeyChord(MedKey.None, MedModifiers.Control | MedModifiers.Alt), chord);
        Assert.Null(capture.KeyUp(MedKey.LeftCtrl));

        // Com outra tecla no meio, não é só modificadores.
        capture.KeyDown(MedKey.LeftCtrl, MedModifiers.Control);
        capture.KeyDown(MedKey.Z, MedModifiers.Control);
        Assert.Null(capture.KeyUp(MedKey.Z));
        Assert.Null(capture.KeyUp(MedKey.LeftCtrl));
    }

    private sealed class FakeSettings(Dictionary<string, string> shortcuts) : MeuEditorDeVideo.Core.Abstractions.ISettingsService
    {
        public MeuEditorDeVideo.Core.Abstractions.AppSettings Current { get; } = new() { Shortcuts = shortcuts };

        public event EventHandler<MeuEditorDeVideo.Core.Abstractions.AppSettings>? Changed
        {
            add { }
            remove { }
        }

        public Task SaveAsync(MeuEditorDeVideo.Core.Abstractions.AppSettings settings, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
