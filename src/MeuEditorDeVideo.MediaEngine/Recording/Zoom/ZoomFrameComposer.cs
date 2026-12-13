// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.MediaEngine.Recording.Zoom;

/// <summary>Imagem do cursor do mouse: BGRA com alfa direto (não multiplicado) e o ponto ativo (a ponta) dentro dela.</summary>
public sealed record CursorSprite(int Width, int Height, int HotX, int HotY, byte[] Bgra);

/// <summary>
/// Monta o quadro gravado com zoom (lógica pura, em BGRA de 32 bits): amplia o recorte <see cref="ZoomView"/> da tela para o
/// quadro inteiro e desenha o cursor no tamanho pedido. Funciona igual em qualquer sistema e é testada com quadros sintéticos.
/// </summary>
public static class ZoomFrameComposer
{
    /// <summary>
    /// Amplia o retângulo <paramref name="view"/> de <paramref name="source"/> (largura × altura, BGRA) para o quadro
    /// inteiro <paramref name="destination"/>, com interpolação bilinear. Sem zoom, apenas copia.
    /// </summary>
    public static void Scale(byte[] source, byte[] destination, int width, int height, ZoomView view)
    {
        var length = width * height * 4;
        if (source.Length < length || destination.Length < length) throw new ArgumentException("Os quadros são menores que width × height.");
        if (view.IsIdentity)
        {
            Buffer.BlockCopy(source, 0, destination, 0, length);
            return;
        }
        var stepX = view.Width / width;
        var stepY = view.Height / height;
        Parallel.For(0, height, y =>
        {
            var sy = Math.Clamp(view.Y + (y + 0.5) * stepY - 0.5, 0, height - 1);
            var y0 = (int)sy;
            var y1 = Math.Min(y0 + 1, height - 1);
            var fy = (int)((sy - y0) * 256);
            var row0 = y0 * width * 4;
            var row1 = y1 * width * 4;
            var outRow = y * width * 4;
            for (var x = 0; x < width; x++)
            {
                var sx = Math.Clamp(view.X + (x + 0.5) * stepX - 0.5, 0, width - 1);
                var x0 = (int)sx;
                var x1 = Math.Min(x0 + 1, width - 1);
                var fx = (int)((sx - x0) * 256);
                var i00 = row0 + x0 * 4;
                var i10 = row0 + x1 * 4;
                var i01 = row1 + x0 * 4;
                var i11 = row1 + x1 * 4;
                var o = outRow + x * 4;
                for (var c = 0; c < 4; c++)
                {
                    var top = source[i00 + c] * (256 - fx) + source[i10 + c] * fx;
                    var bottom = source[i01 + c] * (256 - fx) + source[i11 + c] * fx;
                    destination[o + c] = (byte)((top * (256 - fy) + bottom * fy + 32768) >> 16);
                }
            }
        });
    }

    /// <summary>Posição do ponto ativo do cursor no quadro gravado, para o mouse em (<paramref name="cursorX"/>, <paramref name="cursorY"/>) da área gravada.</summary>
    public static (double X, double Y) ToFrame(ZoomView view, int width, int height, double cursorX, double cursorY) =>
        ((cursorX - view.X) * width / view.Width, (cursorY - view.Y) * height / view.Height);

    /// <summary>
    /// Desenha o cursor em <paramref name="frame"/> com o ponto ativo em (<paramref name="hotspotX"/>, <paramref name="hotspotY"/>),
    /// ampliado <paramref name="scale"/> vezes (interpolação bilinear, mistura pelo alfa). Partes fora do quadro são cortadas.
    /// </summary>
    public static void DrawCursor(byte[] frame, int width, int height, CursorSprite sprite, double hotspotX, double hotspotY, double scale)
    {
        if (scale <= 0 || sprite.Width <= 0 || sprite.Height <= 0) return;
        var left = hotspotX - sprite.HotX * scale;
        var top = hotspotY - sprite.HotY * scale;
        var x0 = Math.Max(0, (int)Math.Floor(left));
        var y0 = Math.Max(0, (int)Math.Floor(top));
        var x1 = Math.Min(width, (int)Math.Ceiling(left + sprite.Width * scale));
        var y1 = Math.Min(height, (int)Math.Ceiling(top + sprite.Height * scale));
        for (var y = y0; y < y1; y++)
        {
            var sy = (y + 0.5 - top) / scale - 0.5;
            for (var x = x0; x < x1; x++)
            {
                var sx = (x + 0.5 - left) / scale - 0.5;
                Sample(sprite, sx, sy, out var b, out var g, out var r, out var a);
                if (a <= 0) continue;
                var o = (y * width + x) * 4;
                // b, g, r já vêm multiplicados pelo alfa.
                var inv = 1 - a;
                frame[o] = (byte)Math.Min(255, b + frame[o] * inv + 0.5);
                frame[o + 1] = (byte)Math.Min(255, g + frame[o + 1] * inv + 0.5);
                frame[o + 2] = (byte)Math.Min(255, r + frame[o + 2] * inv + 0.5);
                frame[o + 3] = 255;
            }
        }
    }

    private static void Sample(CursorSprite s, double sx, double sy, out double b, out double g, out double r, out double a)
    {
        b = g = r = a = 0;
        var x0 = (int)Math.Floor(sx);
        var y0 = (int)Math.Floor(sy);
        var fx = sx - x0;
        var fy = sy - y0;
        for (var dy = 0; dy < 2; dy++)
        {
            for (var dx = 0; dx < 2; dx++)
            {
                var px = x0 + dx;
                var py = y0 + dy;
                if (px < 0 || py < 0 || px >= s.Width || py >= s.Height) continue;
                var weight = (dx == 0 ? 1 - fx : fx) * (dy == 0 ? 1 - fy : fy);
                var i = (py * s.Width + px) * 4;
                var alpha = s.Bgra[i + 3] / 255.0;
                b += s.Bgra[i] * alpha * weight;
                g += s.Bgra[i + 1] * alpha * weight;
                r += s.Bgra[i + 2] * alpha * weight;
                a += alpha * weight;
            }
        }
    }
}
