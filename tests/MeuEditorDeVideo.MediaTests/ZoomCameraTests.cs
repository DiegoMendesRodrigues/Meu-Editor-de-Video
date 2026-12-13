// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.MediaEngine.Recording;
using MeuEditorDeVideo.MediaEngine.Recording.Zoom;

namespace MeuEditorDeVideo.MediaTests;

/// <summary>Zoom da gravação de tela: câmera (recorte, limites, suavização, alternância) e montagem do quadro (ampliação e cursor), sem tela real.</summary>
public class ZoomCameraTests
{
    private const int W = 1920;
    private const int H = 1080;

    private static ZoomView Settle(ZoomCamera camera, double x, double y)
    {
        var view = default(ZoomView);
        for (var i = 0; i < 200; i++) view = camera.Step(1 / 30.0, x, y);
        return view;
    }

    [Fact]
    public void Sem_zoom_o_recorte_e_a_tela_inteira_e_o_cursor_tem_tamanho_normal()
    {
        var camera = new ZoomCamera(W, H);
        var view = camera.Step(1 / 30.0, 500, 300);
        Assert.True(view.IsIdentity);
        Assert.Equal((0, 0, W, H), (view.X, view.Y, view.Width, view.Height));
        Assert.Equal(1.0, view.CursorScale);
    }

    [Fact]
    public void Com_zoom_ligado_amplia_25_por_cento_dobra_o_cursor_e_centraliza_no_mouse()
    {
        var camera = new ZoomCamera(W, H);
        Assert.True(camera.Toggle());
        var view = Settle(camera, 960, 540);
        Assert.Equal(1.25, view.Zoom, 6);
        Assert.Equal(2.0, view.CursorScale, 6);
        Assert.Equal(W / 1.25, view.Width, 6);
        Assert.Equal(H / 1.25, view.Height, 6);
        // O mouse no centro da tela: o recorte fica centrado nele.
        Assert.Equal(960, view.X + view.Width / 2, 3);
        Assert.Equal(540, view.Y + view.Height / 2, 3);
    }

    [Fact]
    public void A_camera_acompanha_o_mouse_com_suavizacao()
    {
        var camera = new ZoomCamera(W, H);
        camera.Toggle();
        Settle(camera, 900, 500);
        // Um passo curto depois de o mouse pular: a câmera anda, mas não chega de uma vez.
        var step = camera.Step(1 / 30.0, 1050, 600);
        var centerX = step.X + step.Width / 2;
        Assert.InRange(centerX, 900.5, 1049);
        var settled = Settle(camera, 1050, 600);
        Assert.Equal(1050, settled.X + settled.Width / 2, 2);
        Assert.Equal(600, settled.Y + settled.Height / 2, 2);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(W, H)]
    [InlineData(-500, 5000)]
    [InlineData(W - 1, 0)]
    public void O_recorte_nunca_sai_da_tela(double x, double y)
    {
        var camera = new ZoomCamera(W, H);
        camera.Toggle();
        for (var i = 0; i < 120; i++)
        {
            var v = camera.Step(1 / 30.0, x, y);
            Assert.InRange(v.X, 0, W);
            Assert.InRange(v.Y, 0, H);
            Assert.True(v.X + v.Width <= W + 1e-9);
            Assert.True(v.Y + v.Height <= H + 1e-9);
        }
        var last = camera.Step(1 / 30.0, x, y);
        // Na borda, o recorte encosta nela (o cursor não fica no centro, mas dentro do quadro).
        if (x <= 0) Assert.Equal(0, last.X, 6);
        if (x >= W) Assert.Equal(W - last.Width, last.X, 6);
    }

    [Fact]
    public void Alternar_de_novo_volta_ao_normal_com_transicao_suave()
    {
        var camera = new ZoomCamera(W, H, transitionSeconds: 0.3);
        camera.Toggle();
        Settle(camera, 960, 540);
        Assert.False(camera.Toggle());
        var middle = camera.Step(0.15, 960, 540);
        Assert.InRange(middle.Zoom, 1.01, 1.24);
        Assert.InRange(middle.CursorScale, 1.01, 1.99);
        var end = Settle(camera, 960, 540);
        Assert.True(end.IsIdentity);
        Assert.Equal(1.0, end.CursorScale, 6);
    }

    [Fact]
    public void O_mouse_na_tela_inteira_aparece_dentro_do_quadro_ampliado()
    {
        var camera = new ZoomCamera(W, H);
        camera.Toggle();
        var view = Settle(camera, 1800, 1000);
        var (fx, fy) = ZoomFrameComposer.ToFrame(view, W, H, 1800, 1000);
        Assert.InRange(fx, 0, W);
        Assert.InRange(fy, 0, H);
    }

    // ---------------------------------------------------------------- quadros sintéticos

    /// <summary>Quadro com um degradê horizontal e um quadrado branco de 100 × 100 em (400, 300).</summary>
    private static byte[] SyntheticFrame(int w, int h)
    {
        var f = new byte[w * h * 4];
        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                var o = (y * w + x) * 4;
                var v = (byte)(x * 255 / (w - 1));
                f[o] = f[o + 1] = f[o + 2] = v;
                f[o + 3] = 255;
            }
        }
        return f;
    }

    private static void Fill(byte[] f, int w, int x0, int y0, int bw, int bh, byte b, byte g, byte r)
    {
        for (var y = y0; y < y0 + bh; y++)
        {
            for (var x = x0; x < x0 + bw; x++)
            {
                var o = (y * w + x) * 4;
                f[o] = b;
                f[o + 1] = g;
                f[o + 2] = r;
                f[o + 3] = 255;
            }
        }
    }

    private static (int Left, int Top, int Right, int Bottom)? Bounds(byte[] f, int w, int h, Func<byte, byte, byte, bool> match)
    {
        int left = int.MaxValue, top = int.MaxValue, right = -1, bottom = -1;
        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                var o = (y * w + x) * 4;
                if (!match(f[o], f[o + 1], f[o + 2])) continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                top = Math.Min(top, y);
                bottom = Math.Max(bottom, y);
            }
        }
        return right < 0 ? null : (left, top, right, bottom);
    }

    [Fact]
    public void Quadro_sintetico_ampliado_1_25_vezes_centrado_no_mouse()
    {
        const int w = 640, h = 360;
        var source = new byte[w * h * 4];
        Fill(source, w, 0, 0, w, h, 0, 0, 0);
        Fill(source, w, 280, 160, 80, 40, 0, 0, 255); // retângulo vermelho 80 × 40 no centro (BGRA: R = 255)
        var destination = new byte[source.Length];
        var camera = new ZoomCamera(w, h);
        camera.Toggle();
        var view = default(ZoomView);
        for (var i = 0; i < 200; i++) view = camera.Step(1 / 30.0, 320, 180);

        ZoomFrameComposer.Scale(source, destination, w, h, view);

        var red = Bounds(destination, w, h, (b, g, r) => r > 200 && b < 60)!.Value;
        var width = red.Right - red.Left + 1;
        var height = red.Bottom - red.Top + 1;
        Assert.InRange(width, 80 * 1.25 - 2, 80 * 1.25 + 2); // 100
        Assert.InRange(height, 40 * 1.25 - 2, 40 * 1.25 + 2); // 50
        // O mouse estava no centro: o retângulo continua no centro do quadro.
        Assert.InRange((red.Left + red.Right) / 2.0, w / 2.0 - 2, w / 2.0 + 2);
        Assert.InRange((red.Top + red.Bottom) / 2.0, h / 2.0 - 2, h / 2.0 + 2);
    }

    [Fact]
    public void Sem_zoom_a_ampliacao_copia_o_quadro()
    {
        const int w = 64, h = 36;
        var source = SyntheticFrame(w, h);
        var destination = new byte[source.Length];
        ZoomFrameComposer.Scale(source, destination, w, h, new ZoomView(0, 0, w, h, 1, 1));
        Assert.Equal(source, destination);
    }

    [Fact]
    public void Cursor_sintetico_fica_com_o_dobro_do_tamanho_no_ponto_do_mouse()
    {
        const int w = 400, h = 300;
        // Cursor 10 × 16, todo verde opaco, ponto ativo no canto superior esquerdo.
        var pixels = new byte[10 * 16 * 4];
        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i + 1] = 255;
            pixels[i + 3] = 255;
        }
        var sprite = new CursorSprite(10, 16, 0, 0, pixels);
        var normal = new byte[w * h * 4];
        var doubled = new byte[w * h * 4];

        ZoomFrameComposer.DrawCursor(normal, w, h, sprite, 100, 80, 1.0);
        ZoomFrameComposer.DrawCursor(doubled, w, h, sprite, 100, 80, ZoomCamera.MaxCursorScale);

        var a = Bounds(normal, w, h, (b, g, r) => g > 128)!.Value;
        var d = Bounds(doubled, w, h, (b, g, r) => g > 128)!.Value;
        Assert.Equal((100, 80), (a.Left, a.Top));
        Assert.Equal((100, 80), (d.Left, d.Top));
        Assert.Equal(10, a.Right - a.Left + 1);
        Assert.Equal(16, a.Bottom - a.Top + 1);
        Assert.Equal(20, d.Right - d.Left + 1);
        Assert.Equal(32, d.Bottom - d.Top + 1);
    }

    [Fact]
    public void Cursor_perto_da_borda_e_cortado_sem_erro_e_o_ponto_ativo_fica_no_lugar()
    {
        const int w = 100, h = 100;
        var sprite = new CursorSprite(4, 4, 2, 2, Enumerable.Repeat((byte)255, 4 * 4 * 4).ToArray());
        var frame = new byte[w * h * 4];
        ZoomFrameComposer.DrawCursor(frame, w, h, sprite, 99, 99, 2.0);
        ZoomFrameComposer.DrawCursor(frame, w, h, sprite, -50, -50, 2.0);
        var painted = Bounds(frame, w, h, (b, g, r) => b > 128)!.Value;
        Assert.Equal(99, painted.Right);
        Assert.Equal(99, painted.Bottom);
        // Com o ponto ativo em (2, 2) e 2×, o sprite cobre 4 pixels antes e 4 depois do mouse: 95..99.
        Assert.Equal(95, painted.Left);
        Assert.Equal(95, painted.Top);
    }

    [Fact]
    public void Argumentos_do_Windows_com_a_tela_pelo_canal_local_usam_quadros_BGRA_com_o_relogio_da_maquina()
    {
        var o = new ScreenRecordingOptions("saida.mp4", true, null, "Microfone", FrameRate: 30);
        var args = RecordingCommandLines.BuildWindowsFeed(o, 1920, 1080, @"\\.\pipe\med-tela-1");
        var text = string.Join(' ', args);
        Assert.Contains(@"-f rawvideo -pixel_format bgra -video_size 1920x1080 -framerate 30 -use_wallclock_as_timestamps 1 -i \\.\pipe\med-tela-1", text);
        Assert.DoesNotContain("gdigrab", text);
        Assert.Contains("audio=Microfone", text);
        Assert.Equal("saida.mp4", args[^1]);
    }
}
