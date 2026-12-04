// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Presentation.Input;

/// <summary>Modificadores de teclado; mesmos valores do <c>ModifierKeys</c> do WPF.</summary>
[Flags]
public enum MedModifiers
{
    None = 0,
    Alt = 1,
    Control = 2,
    Shift = 4,
    Windows = 8,
}
