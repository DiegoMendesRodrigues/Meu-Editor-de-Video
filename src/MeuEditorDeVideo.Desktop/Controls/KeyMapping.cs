// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Input;

namespace MeuEditorDeVideo.Desktop;

/// <summary>
/// Teclas do Avalonia ↔ teclas do Presentation. Os códigos de <see cref="Key"/> do Avalonia são os mesmos do WPF, e
/// os de <see cref="MedKey"/> também (<c>KeyMappingTests</c>), então a tecla é um cast. Modificadores: Control é
/// <see cref="MedModifiers.Control"/> e Meta (a tecla Windows) é <see cref="MedModifiers.Windows"/>.
/// </summary>
public static class KeyMapping
{
    public static MedKey ToMed(this Key key) => (MedKey)(int)key;

    public static Key ToAvalonia(this MedKey key) => (Key)(int)key;

    public static MedModifiers ToMed(this KeyModifiers modifiers)
    {
        var result = MedModifiers.None;
        if (modifiers.HasFlag(KeyModifiers.Alt)) result |= MedModifiers.Alt;
        if (modifiers.HasFlag(KeyModifiers.Shift)) result |= MedModifiers.Shift;
        if (modifiers.HasFlag(KeyModifiers.Control)) result |= MedModifiers.Control;
        if (modifiers.HasFlag(KeyModifiers.Meta)) result |= MedModifiers.Windows;
        return result;
    }

    public static KeyModifiers ToAvalonia(this MedModifiers modifiers)
    {
        var result = KeyModifiers.None;
        if (modifiers.HasFlag(MedModifiers.Alt)) result |= KeyModifiers.Alt;
        if (modifiers.HasFlag(MedModifiers.Shift)) result |= KeyModifiers.Shift;
        if (modifiers.HasFlag(MedModifiers.Control)) result |= KeyModifiers.Control;
        if (modifiers.HasFlag(MedModifiers.Windows)) result |= KeyModifiers.Meta;
        return result;
    }
}
