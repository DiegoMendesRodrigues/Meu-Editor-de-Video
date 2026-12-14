// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Threading;
using MeuEditorDeVideo.Presentation.Input;
using Microsoft.Extensions.Logging;
using SharpHook;
using SharpHook.Data;

namespace MeuEditorDeVideo.Desktop.Services;

/// <summary>Por que o atalho global não está disponível (ou <see cref="None"/> quando está).</summary>
public enum GlobalHotkeyUnavailableReason
{
    None,
    Wayland,
}

/// <summary>Decisão pura (testável) sobre usar ou não o atalho global, a partir do sistema e das variáveis de ambiente.</summary>
public static class GlobalHotkeySupport
{
    /// <summary>
    /// A libuiohook precisa do X11: em sessão Wayland o atalho vale só com a janela em primeiro plano. No Windows
    /// vale sempre.
    /// </summary>
    public static GlobalHotkeyUnavailableReason Evaluate(bool isLinux, Func<string, string?> getEnv)
    {
        if (!isLinux) return GlobalHotkeyUnavailableReason.None;
        var sessionType = getEnv("XDG_SESSION_TYPE");
        if (string.Equals(sessionType, "wayland", StringComparison.OrdinalIgnoreCase)) return GlobalHotkeyUnavailableReason.Wayland;
        if (string.IsNullOrEmpty(sessionType) && !string.IsNullOrEmpty(getEnv("WAYLAND_DISPLAY")) && string.IsNullOrEmpty(getEnv("DISPLAY")))
            return GlobalHotkeyUnavailableReason.Wayland;
        return GlobalHotkeyUnavailableReason.None;
    }

    /// <summary>Escolhe a implementação para o sistema atual: SharpHook, ou a sem efeito quando não há suporte.</summary>
    public static IGlobalHotkey Create(ILogger? logger)
    {
        var reason = Evaluate(OperatingSystem.IsLinux(), Environment.GetEnvironmentVariable);
        if (reason == GlobalHotkeyUnavailableReason.Wayland)
        {
            logger?.LogWarning("Sessão Wayland: o atalho global (F10 da gravação de tela) não está disponível; vale só com a janela em primeiro plano.");
            return new NoGlobalHotkey();
        }
        return new SharpHookGlobalHotkey(logger);
    }
}

/// <summary>
/// Atalho global com SharpHook (libuiohook). O gancho de teclado só é iniciado no primeiro <see cref="Register"/> e
/// encerrado quando o último atalho é removido. Se não puder iniciar, registra um aviso, passa a informar <see cref="IsGlobal"/> = false e os atalhos valem só com a janela.
/// </summary>
public sealed class SharpHookGlobalHotkey : IGlobalHotkey, IDisposable
{
    private readonly ILogger? _logger;
    private readonly object _gate = new();
    private readonly List<Entry> _entries = [];
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private MedModifiers _held;
    private SimpleGlobalHook? _hook;
    private bool _failed;
    private bool _disposed;

    public SharpHookGlobalHotkey(ILogger? logger = null) => _logger = logger;

    /// <summary>Código do SharpHook para a tecla; null quando não há mapeamento (F1–F24, A–Z, 0–9 e teclas de edição).</summary>
    public static KeyCode? ToKeyCode(MedKey key)
    {
        var name = key switch
        {
            >= MedKey.D0 and <= MedKey.D9 => "Vc" + (key - MedKey.D0),
            >= MedKey.A and <= MedKey.Z => "Vc" + key,
            >= MedKey.F1 and <= MedKey.F24 => "Vc" + key,
            MedKey.Escape => "VcEscape",
            MedKey.Space => "VcSpace",
            MedKey.Pause => "VcPause",
            MedKey.PrintScreen => "VcPrintScreen",
            MedKey.Return => "VcEnter",
            MedKey.Tab => "VcTab",
            MedKey.Back => "VcBackspace",
            MedKey.Insert => "VcInsert",
            MedKey.Delete => "VcDelete",
            MedKey.Home => "VcHome",
            MedKey.End => "VcEnd",
            MedKey.PageUp => "VcPageUp",
            MedKey.PageDown => "VcPageDown",
            _ => null,
        };
        return name is not null && Enum.TryParse<KeyCode>(name, out var code) ? code : null;
    }

    /// <summary>Verdadeiro enquanto o gancho não falhou (antes do primeiro registro ainda não se sabe).</summary>
    public bool IsGlobal
    {
        get
        {
            lock (_gate) return !_failed && !_disposed;
        }
    }

    public IDisposable Register(MedKey key, Action pressed) => RegisterCore(key, null, pressed);

    public IDisposable Register(MedKey key, MedModifiers modifiers, Action pressed) => RegisterCore(key, modifiers, pressed);

    /// <summary>Modificador do SharpHook para a tecla (nenhum se não é modificador); Windows/Meta conta como outra tecla.</summary>
    public static MedModifiers ModifierOf(KeyCode code) => code switch
    {
        KeyCode.VcLeftControl or KeyCode.VcRightControl => MedModifiers.Control,
        KeyCode.VcLeftShift or KeyCode.VcRightShift => MedModifiers.Shift,
        KeyCode.VcLeftAlt or KeyCode.VcRightAlt => MedModifiers.Alt,
        _ => MedModifiers.None,
    };

    private IDisposable RegisterCore(MedKey key, MedModifiers? modifiers, Action pressed)
    {
        // Sem tecla: toque só nos modificadores; o código fica nulo e o detector faz o reconhecimento.
        var tap = key == MedKey.None && modifiers is { } m && m != MedModifiers.None;
        var code = ToKeyCode(key);
        var entry = new Entry(this, code, pressed, modifiers, tap ? new ModifierTapDetector(modifiers!.Value) : null);
        lock (_gate)
        {
            if (_disposed || _failed || (code is null && !tap)) return entry;
            _entries.Add(entry);
            if (_hook is null)
            {
                _hook = StartHook();
                if (_hook is null)
                {
                    _entries.Clear();
                    _failed = true;
                }
            }
        }
        return entry;
    }

    private SimpleGlobalHook? StartHook()
    {
        SimpleGlobalHook? hook = null;
        try
        {
            hook = new SimpleGlobalHook();
            hook.KeyPressed += OnKeyPressed;
            hook.KeyReleased += OnKeyReleased;
            var enabled = new TaskCompletionSource();
            hook.HookEnabled += (_, _) => enabled.TrySetResult();
            var run = hook.RunAsync(GlobalHookType.Keyboard);
            // Falhas ao iniciar (biblioteca ausente, permissão negada) chegam pela tarefa; o sucesso, pelo evento.
            Task.WhenAny(run, enabled.Task, Task.Delay(TimeSpan.FromSeconds(3))).GetAwaiter().GetResult();
            if (run.IsCompleted)
            {
                run.GetAwaiter().GetResult();
                throw new InvalidOperationException("O gancho de teclado terminou logo ao iniciar.");
            }
            if (!enabled.Task.IsCompleted) throw new TimeoutException("O gancho de teclado não iniciou a tempo.");
            return hook;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Não foi possível iniciar o atalho global; o atalho vale só com a janela em primeiro plano.");
            try { hook?.Dispose(); } catch (Exception) { }
            return null;
        }
    }

    private void OnKeyPressed(object? sender, KeyboardHookEventArgs e)
    {
        var code = e.Data.KeyCode;
        var modifier = ModifierOf(code);
        Entry[] hit;
        lock (_gate)
        {
            if (modifier != MedModifiers.None)
            {
                _held |= modifier;
                foreach (var entry in _entries.Where(x => x.Tap is not null)) entry.Tap!.OnModifier(modifier, true, _clock.Elapsed);
                if (_entries.Any(x => x.Tap is not null)) _logger?.LogInformation("Atalho de zoom: {Modificador} apertado ({Codigo}).", modifier, code);
                return;
            }
            foreach (var entry in _entries.Where(x => x.Tap is not null)) entry.Tap!.OnOtherInput();
            if (_entries.Any(x => x.Tap is not null) && _held != MedModifiers.None) _logger?.LogInformation("Atalho de zoom: outra tecla com {Modificadores} apertados; o toque não vale.", _held);
            // Atalho com tecla: a tecla certa e, quando há modificadores pedidos, exatamente esses apertados.
            hit = _entries.Where(x => x.Code == code && x.Tap is null && (x.Modifiers is null || x.Modifiers == _held)).ToArray();
        }
        foreach (var entry in hit)
            Dispatcher.UIThread.Post(entry.Pressed);
    }

    private void OnKeyReleased(object? sender, KeyboardHookEventArgs e)
    {
        var modifier = ModifierOf(e.Data.KeyCode);
        if (modifier == MedModifiers.None) return;
        var fired = new List<Entry>();
        lock (_gate)
        {
            _held &= ~modifier;
            foreach (var entry in _entries.Where(x => x.Tap is not null))
                if (entry.Tap!.OnModifier(modifier, false, _clock.Elapsed)) fired.Add(entry);
            if (_entries.Any(x => x.Tap is not null)) _logger?.LogInformation("Atalho de zoom: {Modificador} solto; toque reconhecido: {Reconhecido}.", modifier, fired.Count > 0);
        }
        foreach (var entry in fired)
            Dispatcher.UIThread.Post(entry.Pressed);
    }

    private void Remove(Entry entry)
    {
        SimpleGlobalHook? toStop;
        lock (_gate)
        {
            if (!_entries.Remove(entry) || _entries.Count > 0) return;
            toStop = _hook;
            _hook = null;
        }
        StopHook(toStop);
    }

    private void StopHook(SimpleGlobalHook? hook)
    {
        if (hook is null) return;
        try
        {
            hook.KeyPressed -= OnKeyPressed;
            hook.KeyReleased -= OnKeyReleased;
            hook.Dispose();
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Falha ao encerrar o atalho global.");
        }
    }

    public void Dispose()
    {
        SimpleGlobalHook? toStop;
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            _entries.Clear();
            toStop = _hook;
            _hook = null;
        }
        StopHook(toStop);
    }

    private sealed class Entry(SharpHookGlobalHotkey owner, KeyCode? code, Action pressed, MedModifiers? modifiers = null, ModifierTapDetector? tap = null) : IDisposable
    {
        private int _disposed;

        /// <summary>Modificadores exigidos (nulo = ignora os modificadores).</summary>
        public MedModifiers? Modifiers => modifiers;

        /// <summary>Detector do toque só nos modificadores (nulo nos atalhos com tecla).</summary>
        public ModifierTapDetector? Tap => tap;

        public KeyCode? Code => code;

        public Action Pressed => pressed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0) owner.Remove(this);
        }
    }
}
