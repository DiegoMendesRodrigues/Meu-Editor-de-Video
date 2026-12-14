// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Diagnostics;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MeuEditorDeVideo.MediaEngine.Recording.Zoom;

namespace MeuEditorDeVideo.MediaEngine.Recording;

/// <summary>
/// Windows: captura a tela com GDI (cópia da área gravada), desenha o cursor do mouse e aplica o zoom da gravação
/// (<see cref="ZoomCamera"/>) quadro a quadro; os quadros BGRA seguem para o ffmpeg por um canal local (named pipe, sem
/// rede). Cada quadro é enviado com o relógio da máquina como horário (o ffmpeg usa <c>-use_wallclock_as_timestamps</c>).
/// </summary>
[SupportedOSPlatform("windows")]
public sealed partial class WindowsScreenFeed : IScreenFeed
{
    private readonly int _x;
    private readonly int _y;
    private readonly int _width;
    private readonly int _height;
    private readonly int _fps;
    private readonly bool _showCursor;
    private readonly NamedPipeServerStream _pipe;
    private readonly ZoomCamera _camera;
    private readonly CancellationTokenSource _cancel = new();
    private readonly object _gate = new();
    private readonly Dictionary<IntPtr, CursorSprite?> _sprites = [];
    private Thread? _thread;
    private int _stopped;

    /// <param name="area">Retângulo capturado (X, Y, largura, altura), em pixels físicos da área de trabalho virtual.</param>
    public WindowsScreenFeed((int X, int Y, int Width, int Height) area, int fps, bool showCursor)
    {
        (_x, _y, _width, _height) = (area.X, area.Y, area.Width / 2 * 2, area.Height / 2 * 2);
        _fps = Math.Clamp(fps, 5, 60);
        _showCursor = showCursor;
        _camera = new ZoomCamera(_width, _height);
        PipeName = "med-tela-" + Guid.NewGuid().ToString("N");
        _pipe = new NamedPipeServerStream(PipeName, PipeDirection.Out, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 0, _width * _height * 4 * 2);
    }

    public string PipeName { get; }

    /// <summary>Caminho do canal para o ffmpeg.</summary>
    public string PipePath => @"\\.\pipe\" + PipeName;

    public int Width => _width;

    public int Height => _height;

    public bool IsZoomOn
    {
        get
        {
            lock (_gate) return _camera.Enabled;
        }
    }

    public bool ToggleZoom()
    {
        lock (_gate) return _camera.Toggle();
    }

    public void Start()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = "Captura de tela", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    public void Stop()
    {
        if (Interlocked.Exchange(ref _stopped, 1) != 0) return;
        _cancel.Cancel();
        _thread?.Join(TimeSpan.FromSeconds(5));
        try { _pipe.Dispose(); }
        catch (IOException) { }
    }

    public void Dispose()
    {
        Stop();
        _cancel.Dispose();
    }

    private void Run()
    {
        var previousDpi = SetThreadDpiAwarenessContext(new IntPtr(-4));
        var screenDc = GetDC(IntPtr.Zero);
        var memoryDc = CreateCompatibleDC(screenDc);
        var info = new BitmapInfoHeader { Size = Marshal.SizeOf<BitmapInfoHeader>(), Width = _width, Height = -_height, Planes = 1, BitCount = 32 };
        var bitmap = CreateDIBSection(memoryDc, ref info, 0, out var bits, IntPtr.Zero, 0);
        var oldBitmap = bitmap != IntPtr.Zero ? SelectObject(memoryDc, bitmap) : IntPtr.Zero;
        var live = false;
        var liveOn = false;
        var shown = new ZoomView(0, 0, _width, _height, 1, 1);
        try
        {
            if (bitmap == IntPtr.Zero) return;
            // Tela principal inteira: o zoom é feito pela Lupa do Windows, então aparece na tela enquanto grava e já vem na captura.
            // Qualquer outra área (janela, outro monitor, vários monitores) usa o zoom por software, só no arquivo gravado.
            live = Math.Abs(_x) <= 1 && Math.Abs(_y) <= 1 && Math.Abs(GetSystemMetrics(0) - _width) <= 1 && Math.Abs(GetSystemMetrics(1) - _height) <= 1
                   && MagInitialize();
            if (!_pipe.WaitForConnectionAsync(_cancel.Token).Wait(TimeSpan.FromSeconds(30), _cancel.Token)) return;
            var raw = new byte[_width * _height * 4];
            var scaled = new byte[raw.Length];
            var clock = Stopwatch.StartNew();
            var frameTicks = Stopwatch.Frequency / _fps;
            var next = clock.ElapsedTicks;
            var last = next;
            while (!_cancel.IsCancellationRequested)
            {
                var now = clock.ElapsedTicks;
                var dt = (now - last) / (double)Stopwatch.Frequency;
                last = now;

                if (BitBlt(memoryDc, 0, 0, _width, _height, screenDc, _x, _y, SrcCopy | CaptureBlt))
                    Marshal.Copy(bits, raw, 0, raw.Length);

                var cursor = ReadCursor();
                var cursorX = (cursor?.X ?? _width / 2.0) - _x;
                var cursorY = (cursor?.Y ?? _height / 2.0) - _y;
                ZoomView view;
                lock (_gate) view = _camera.Step(dt, cursorX, cursorY);

                var frame = raw;
                if (live)
                {
                    // O quadro capturado já mostra o que a Lupa exibia no quadro anterior; o cursor é desenhado nessa mesma posição.
                    var drawn = shown with { CursorScale = view.CursorScale };
                    if (!view.IsIdentity || liveOn)
                    {
                        if (MagSetFullscreenTransform((float)view.Zoom, (int)Math.Round(_x + view.X), (int)Math.Round(_y + view.Y)))
                            liveOn = !view.IsIdentity;
                        else
                        {
                            live = false; // a Lupa não respondeu: segue com o zoom por software
                            MagUninitialize();
                        }
                    }
                    shown = view;
                    view = drawn;
                }
                else if (!view.IsIdentity)
                {
                    ZoomFrameComposer.Scale(raw, scaled, _width, _height, view);
                    frame = scaled;
                }
                if (_showCursor && cursor is { Sprite: { } sprite })
                {
                    // O quadro sem zoom é o próprio buffer capturado: o cursor desenhado nele some no próximo quadro (a captura sobrescreve tudo).
                    var (fx, fy) = ZoomFrameComposer.ToFrame(view, _width, _height, cursorX, cursorY);
                    ZoomFrameComposer.DrawCursor(frame, _width, _height, sprite, fx, fy, view.CursorScale);
                }

                try { _pipe.Write(frame, 0, frame.Length); }
                catch (IOException) { break; }
                catch (ObjectDisposedException) { break; }

                next += frameTicks;
                Pace(clock, ref next, frameTicks);
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or AggregateException or IOException or ObjectDisposedException or InvalidOperationException)
        {
            // Parada normal ou ffmpeg encerrado: o chamador percebe pelo processo.
        }
        finally
        {
            if (live)
            {
                MagSetFullscreenTransform(1f, 0, 0);
                MagUninitialize();
            }
            if (oldBitmap != IntPtr.Zero) SelectObject(memoryDc, oldBitmap);
            if (bitmap != IntPtr.Zero) DeleteObject(bitmap);
            DeleteDC(memoryDc);
            _ = ReleaseDC(IntPtr.Zero, screenDc);
            if (previousDpi != IntPtr.Zero) SetThreadDpiAwarenessContext(previousDpi);
            try { _pipe.Dispose(); }
            catch (IOException) { }
        }
    }

    /// <summary>Espera até o próximo quadro; se a captura atrasou, não tenta recuperar (o horário do relógio mantém a duração certa).</summary>
    private void Pace(Stopwatch clock, ref long next, long frameTicks)
    {
        var now = clock.ElapsedTicks;
        if (now - next > frameTicks * 4)
        {
            next = now;
            return;
        }
        var wait = (next - now) * 1000.0 / Stopwatch.Frequency;
        if (wait > 2) Thread.Sleep((int)(wait - 1));
        while (clock.ElapsedTicks < next && !_cancel.IsCancellationRequested) Thread.SpinWait(50);
    }

    private sealed record CursorState(int X, int Y, CursorSprite? Sprite);

    private CursorState? ReadCursor()
    {
        var ci = new CursorInfo { Size = Marshal.SizeOf<CursorInfo>() };
        if (!GetCursorInfo(ref ci)) return null;
        if ((ci.Flags & CursorShowing) == 0) return new CursorState(ci.X, ci.Y, null);
        if (!_sprites.TryGetValue(ci.Handle, out var sprite))
        {
            sprite = WindowsCursorSprites.Read(ci.Handle);
            if (_sprites.Count > 64) _sprites.Clear();
            _sprites[ci.Handle] = sprite;
        }
        return new CursorState(ci.X, ci.Y, sprite);
    }

    private const int SrcCopy = 0x00CC0020;
    private const int CaptureBlt = 0x40000000;
    private const int CursorShowing = 1;

    [StructLayout(LayoutKind.Sequential)]
    private struct CursorInfo
    {
        public int Size;
        public int Flags;
        public IntPtr Handle;
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public int Size;
        public int Width;
        public int Height;
        public short Planes;
        public short BitCount;
        public int Compression;
        public int SizeImage;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public int ClrUsed;
        public int ClrImportant;
    }

    [LibraryImport("user32.dll", EntryPoint = "GetCursorInfo")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorInfo(ref CursorInfo info);

    [LibraryImport("Magnification.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MagInitialize();

    [LibraryImport("Magnification.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MagUninitialize();

    [LibraryImport("Magnification.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MagSetFullscreenTransform(float magnification, int xOffset, int yOffset);

    [LibraryImport("user32.dll")]
    private static partial int GetSystemMetrics(int index);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetDC(IntPtr hwnd);

    [LibraryImport("user32.dll")]
    private static partial int ReleaseDC(IntPtr hwnd, IntPtr dc);

    [LibraryImport("user32.dll")]
    private static partial IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    [LibraryImport("gdi32.dll")]
    private static partial IntPtr CreateCompatibleDC(IntPtr dc);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteDC(IntPtr dc);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(IntPtr handle);

    [LibraryImport("gdi32.dll")]
    private static partial IntPtr SelectObject(IntPtr dc, IntPtr handle);

    [LibraryImport("gdi32.dll")]
    private static partial IntPtr CreateDIBSection(IntPtr dc, ref BitmapInfoHeader info, uint usage, out IntPtr bits, IntPtr section, uint offset);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool BitBlt(IntPtr destination, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int rop);
}
