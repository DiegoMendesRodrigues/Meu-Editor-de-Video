// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Desktop.Services;
using MeuEditorDeVideo.Presentation.Input;
using SharpHook.Data;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Toque só nos modificadores (Ctrl+Alt) do atalho global do zoom: sequências de eventos do teclado.</summary>
public class ModifierTapDetectorTests
{
    private const MedModifiers C = MedModifiers.Control;
    private const MedModifiers A = MedModifiers.Alt;
    private static readonly TimeSpan T0 = TimeSpan.Zero;

    private static ModifierTapDetector CtrlAlt() => new(C | A);

    [Fact]
    public void Ctrl_e_Alt_apertados_e_soltos_disparam_uma_vez_ao_soltar_o_primeiro()
    {
        var d = CtrlAlt();
        Assert.False(d.OnModifier(C, true, T0));
        Assert.False(d.OnModifier(A, true, T0 + TimeSpan.FromMilliseconds(50)));
        Assert.True(d.OnModifier(A, false, T0 + TimeSpan.FromMilliseconds(150)));
        Assert.False(d.OnModifier(C, false, T0 + TimeSpan.FromMilliseconds(180)));
    }

    [Fact]
    public void A_ordem_de_apertar_e_soltar_nao_importa()
    {
        var d = CtrlAlt();
        d.OnModifier(A, true, T0);
        d.OnModifier(C, true, T0);
        Assert.True(d.OnModifier(A, false, T0 + TimeSpan.FromMilliseconds(100)));
    }

    [Fact]
    public void Outra_tecla_no_meio_cancela_o_toque()
    {
        var d = CtrlAlt();
        d.OnModifier(C, true, T0);
        d.OnModifier(A, true, T0);
        d.OnOtherInput(); // Ctrl+Alt+Del, Ctrl+Alt+T, AltGr+tecla...
        Assert.False(d.OnModifier(A, false, T0 + TimeSpan.FromMilliseconds(100)));
        Assert.False(d.OnModifier(C, false, T0 + TimeSpan.FromMilliseconds(120)));
        // O toque seguinte, limpo, volta a valer.
        d.OnModifier(C, true, T0 + TimeSpan.FromSeconds(1));
        d.OnModifier(A, true, T0 + TimeSpan.FromSeconds(1));
        Assert.True(d.OnModifier(C, false, T0 + TimeSpan.FromSeconds(1.1)));
    }

    [Fact]
    public void So_um_dos_modificadores_ou_modificadores_a_mais_nao_disparam()
    {
        var d = CtrlAlt();
        d.OnModifier(C, true, T0);
        Assert.False(d.OnModifier(C, false, T0 + TimeSpan.FromMilliseconds(80)));

        d.OnModifier(C, true, T0);
        d.OnModifier(A, true, T0);
        d.OnModifier(MedModifiers.Shift, true, T0);
        Assert.False(d.OnModifier(MedModifiers.Shift, false, T0 + TimeSpan.FromMilliseconds(80)));
        Assert.False(d.OnModifier(A, false, T0 + TimeSpan.FromMilliseconds(90)));
        Assert.False(d.OnModifier(C, false, T0 + TimeSpan.FromMilliseconds(95)));
    }

    [Fact]
    public void Segurar_por_muito_tempo_nao_e_um_toque()
    {
        var d = CtrlAlt();
        d.OnModifier(C, true, T0);
        d.OnModifier(A, true, T0);
        Assert.False(d.OnModifier(A, false, T0 + ModifierTapDetector.MaxHold + TimeSpan.FromMilliseconds(1)));
    }

    [Fact]
    public void Repeticao_automatica_da_tecla_apertada_nao_atrapalha()
    {
        var d = CtrlAlt();
        d.OnModifier(C, true, T0);
        for (var i = 0; i < 5; i++) d.OnModifier(A, true, T0 + TimeSpan.FromMilliseconds(30 * i));
        Assert.True(d.OnModifier(C, false, T0 + TimeSpan.FromMilliseconds(300)));
    }

    [Fact]
    public void SharpHook_reconhece_os_modificadores_nos_dois_lados()
    {
        Assert.Equal(MedModifiers.Control, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcLeftControl));
        Assert.Equal(MedModifiers.Control, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcRightControl));
        Assert.Equal(MedModifiers.Alt, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcLeftAlt));
        Assert.Equal(MedModifiers.Alt, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcRightAlt));
        Assert.Equal(MedModifiers.Shift, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcLeftShift));
        Assert.Equal(MedModifiers.None, SharpHookGlobalHotkey.ModifierOf(KeyCode.VcA));
    }

    [Fact]
    public void Um_soltar_perdido_nao_impede_os_toques_seguintes()
    {
        var d = CtrlAlt();
        // O Alt foi apertado e o "soltou" nunca chegou (o outro programa tinha o foco).
        d.OnModifier(A, true, T0);
        var depois = T0 + TimeSpan.FromSeconds(30);
        d.OnModifier(C, true, depois);
        d.OnModifier(A, true, depois + TimeSpan.FromMilliseconds(40));
        Assert.True(d.OnModifier(A, false, depois + TimeSpan.FromMilliseconds(140)));
    }
}
