// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.Input;

namespace MeuEditorDeVideo.Desktop.Services;

/// <summary>
/// Reconhece um "toque" nos modificadores sem outra tecla (ex.: Ctrl+Alt apertados e soltos), para o atalho global do zoom
/// da gravação de tela. O toque vale quando, desde o primeiro modificador apertado até o primeiro solto, os modificadores
/// apertados juntos foram exatamente os esperados, nenhuma outra tecla foi apertada no meio (assim Ctrl+Alt+Del, Ctrl+Alt+T
/// ou AltGr+tecla não disparam) e o toque durou no máximo <see cref="MaxHold"/>. Dispara uma vez, ao soltar o primeiro.
/// Lógica pura (sem SharpHook), testada com sequências de eventos.
/// </summary>
public sealed class ModifierTapDetector(MedModifiers target, TimeSpan? maxHold = null)
{
    private readonly TimeSpan _maxHold = maxHold ?? MaxHold;
    private MedModifiers _held;
    private MedModifiers _peak;
    private bool _active;
    private bool _tainted;
    private bool _fired;
    private TimeSpan _startedAt;

    /// <summary>Duração máxima do toque (acima disso o usuário está segurando as teclas para outra coisa).</summary>
    public static readonly TimeSpan MaxHold = TimeSpan.FromMilliseconds(1500);

    public MedModifiers Target { get; } = target;

    /// <summary>Um modificador foi apertado (<paramref name="down"/>) ou solto; devolve true quando o toque se completou.</summary>
    public bool OnModifier(MedModifiers modifier, bool down, TimeSpan now)
    {
        if (modifier == MedModifiers.None) return false;
        if (down)
        {
            // Estado preso (um "soltou" perdido, ex.: o outro programa estava em primeiro plano como administrador): passado o
            // tempo máximo do toque, recomeça do zero em vez de nunca mais reconhecer o atalho.
            if (_active && now - _startedAt > _maxHold) Reset();
            _held |= modifier;
            if (!_active)
            {
                _active = true;
                _tainted = false;
                _fired = false;
                _peak = MedModifiers.None;
                _startedAt = now;
            }
            _peak |= _held;
            return false;
        }

        var fire = _active && !_tainted && !_fired && _peak == Target && now - _startedAt <= _maxHold;
        _held &= ~modifier;
        if (fire) _fired = true;
        if (_held == MedModifiers.None) _active = false;
        return fire;
    }

    /// <summary>Qualquer outra tecla (ou o mouse) foi apertada: o toque em andamento deixa de valer.</summary>
    public void OnOtherInput()
    {
        if (_active) _tainted = true;
    }

    public void Reset()
    {
        _held = _peak = MedModifiers.None;
        _active = _tainted = _fired = false;
    }
}
