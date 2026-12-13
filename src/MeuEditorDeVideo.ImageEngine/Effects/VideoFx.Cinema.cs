// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>Famílias Cinematográficos, Iluminação e Distorção e glitch (sinal digital) do catálogo visual.</summary>
internal static partial class VideoFx
{
    // ------------------------------------------------------------------ cinema

    private static byte[] Cinema(byte[] px, int w, int h, int style, double a, double ts, int seed)
    {
        switch (style)
        {
            case 0: FilmGrain(px, w, h, a, ts, seed); return px;
            case 1: FilmBurn(px, w, h, a, ts, seed); return px;
            case 2: Anamorphic(px, w, h, a); return px;
            case 3: return BokehLights(px, w, h, a, ts, seed);
            default: return RadialAberration(px, w, h, a);
        }
    }

    /// <summary>Grão de filme: ruído triangular que muda a 24 quadros por segundo, mais forte nos tons médios.</summary>
    private static void FilmGrain(byte[] px, int w, int h, double a, double ts, int seed)
    {
        var salt = (int)Math.Floor(ts * 24) * 131 + seed * 7919;
        var g = Math.Max(1, (int)Math.Round(h / 600.0));
        var amp = a * 0.24 * 255;
        Rows(h, y =>
        {
            var cy = y / g * 7919;
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var cell = x / g + cy;
                var n = Hash(cell, salt) + Hash(cell, salt + 1) - 1;
                var l = (0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]) / 255;
                var d = n * amp * (0.3 + 2.8 * l * (1 - l));
                px[i] = ToByte(px[i] + d + (Hash(cell, salt + 2) - 0.5) * amp * 0.15);
                px[i + 1] = ToByte(px[i + 1] + d + (Hash(cell, salt + 3) - 0.5) * amp * 0.15);
                px[i + 2] = ToByte(px[i + 2] + d + (Hash(cell, salt + 4) - 0.5) * amp * 0.15);
            }
        });
    }

    /// <summary>Queima de filme: manchas quentes (vermelho, laranja, amarelo) que crescem de um lado e estouram em branco no pico.</summary>
    private static void FilmBurn(byte[] px, int w, int h, double a, double ts, int seed)
    {
        const double Period = 4;
        var cycle = (int)Math.Floor(ts / Period);
        var p = ts / Period - cycle;
        var env = Math.Sin(Math.PI * p);
        env *= env;
        var ox = Hash(cycle, seed + 3) * 50;
        var fromLeft = (cycle + seed) % 2 == 0;
        var m = (double)Math.Max(w, h);
        var field = new LowField(w, h, Math.Max(6, w / 120), (x, y) => Fbm(x / m * 3 + ox, y / m * 3 + ox * 0.37, seed + 17));
        Rgb red = new(205, 30, 10), orange = new(255, 130, 20), pale = new(255, 235, 150);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var fx = (double)x / w;
                var side = 0.45 + 0.55 * (fromLeft ? 1 - fx : fx);
                var v = (field.At(x, y) * side - (1 - env * 1.05)) * 3.2;
                if (v <= 0) continue;
                v = Math.Min(1, v);
                var c = v < 0.5 ? Mix(red, orange, v * 2) : Mix(orange, pale, (v - 0.5) * 2);
                Screen(px, (y * w + x) * 4, c, Math.Min(1, v * 1.5) * Math.Min(1, a * 1.3));
            }
        });
    }

    /// <summary>Anamórfico: as luzes fortes ganham um rastro horizontal azulado, como nas lentes de cinema.</summary>
    private static void Anamorphic(byte[] px, int w, int h, double a)
    {
        var bright = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var l = (0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]) / 255;
                var f = SmoothStep(0.5, 0.9, l);
                bright[i] = (byte)(px[i] * f);
                bright[i + 1] = (byte)(px[i + 1] * f);
                bright[i + 2] = (byte)(px[i + 2] * f);
                bright[i + 3] = 255;
            }
        });
        EffectProcessor.BlurFx(bright, w, h, Math.Max(1, h * 0.003));

        // Rastro: filtro recursivo (máximo com decaimento) nos dois sentidos; guarda o brilho do ponto original.
        var decay = (float)Math.Exp(-1.0 / Math.Max(4, w * 0.25));
        Rows(h, y =>
        {
            var row = y * w * 4;
            for (var c = 0; c < 3; c++)
            {
                float acc = 0;
                for (var x = 0; x < w; x++)
                {
                    acc = Math.Max(bright[row + x * 4 + c], acc * decay);
                    bright[row + x * 4 + c] = (byte)acc;
                }
                acc = 0;
                for (var x = w - 1; x >= 0; x--)
                {
                    acc = Math.Max(bright[row + x * 4 + c], acc * decay);
                    bright[row + x * 4 + c] = (byte)acc;
                }
            }
        });
        var k = Math.Min(1.0, a * 2.2);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                // Leve dominante fria nas sombras, típica das lentes anamórficas.
                var l = (0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]) / 255;
                var cool = 0.12 * a * (1 - l);
                px[i] = ToByte(px[i] * (1 + cool));
                px[i + 2] = ToByte(px[i + 2] * (1 - cool * 0.8));
                Screen(px, i, new Rgb(bright[i + 2] * 0.5, bright[i + 1] * 0.8, bright[i] * 1.2), k);
            }
        });
        // Faixas de tela larga (2,39:1), proporcionais à intensidade.
        var bars = (int)(Math.Max(0, 1 - w / (double)h / 2.39) / 2 * h * Math.Min(1, a * 1.2));
        if (bars > 0)
        {
            FillRect(px, w, h, 0, 0, w, bars, Black, 1);
            FillRect(px, w, h, 0, h - bars, w, h, Black, 1);
        }
    }

    /// <summary>Bokeh: desfoque de lente e discos luminosos no lugar dos pontos de luz mais fortes.</summary>
    private static byte[] BokehLights(byte[] px, int w, int h, double a, double ts, int seed)
    {
        var src = (byte[])px.Clone();
        var blur = a * 0.016 * h;
        if (blur >= 1) EffectProcessor.BlurFx(px, w, h, blur);
        var cell = Math.Max(7, h / 26);
        var id = 0;
        for (var cy = 0; cy < h; cy += cell)
        {
            for (var cx = 0; cx < w; cx += cell, id++)
            {
                double best = 0;
                int bx = cx, by = cy;
                for (var y = cy; y < Math.Min(h, cy + cell); y += 2)
                {
                    for (var x = cx; x < Math.Min(w, cx + cell); x += 2)
                    {
                        var i = (y * w + x) * 4;
                        var l = (0.0722 * src[i] + 0.7152 * src[i + 1] + 0.2126 * src[i + 2]) / 255;
                        if (l > best) { best = l; bx = x; by = y; }
                    }
                }
                if (best < 0.68) continue;
                var s = (by * w + bx) * 4;
                var c = new Rgb(Math.Min(255, src[s + 2] * 1.15 + 20), Math.Min(255, src[s + 1] * 1.15 + 20), Math.Min(255, src[s] * 1.15 + 20));
                var radius = cell * (0.8 + 0.7 * Hash(id, seed + 5)) * (1 + 0.08 * Math.Sin(ts * 1.5 + id));
                Stamp(px, w, h, bx, by, radius, BokehDisc, c, Math.Min(1, a * 0.7) * Math.Min(1, (best - 0.55) * 2), screen: true);
            }
        }
        return px;
    }

    /// <summary>Aberração cromática de lente: vermelho e azul se afastam do centro, mais nas bordas.</summary>
    private static byte[] RadialAberration(byte[] px, int w, int h, double a)
    {
        var k = a * 0.035;
        var dst = (byte[])px.Clone();
        double cx = w / 2.0, cy = h / 2.0;
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double dx = x - cx, dy = y - cy;
                dst[i + 2] = ToByte(SampleChannel(px, w, h, cx + dx * (1 + k), cy + dy * (1 + k), 2));
                dst[i] = ToByte(SampleChannel(px, w, h, cx + dx * (1 - k), cy + dy * (1 - k), 0));
            }
        });
        return dst;
    }

    // ------------------------------------------------------------------ iluminação

    private static byte[] Lighting(byte[] px, int w, int h, int style, double a, double ts, int seed, double ox, double oy)
    {
        switch (style)
        {
            case 0: GodRays(px, w, h, a, ts, ox, oy); return px;
            case 1: LightSweep(px, w, h, a, ts, seed); return px;
            case 2: Flash(px, a, ts, seed); return px;
            default:
            {
                var m = 0.5 + 0.5 * Math.Sin(ts * Math.PI * 1.4);
                Multiply(px, 1 + a * 0.5 * m, 1 + a * 0.4 * m, 1 + a * 0.2 * m);
                BlendAll(px, new Rgb(255, 230, 190), a * 0.12 * m);
                return px;
            }
        }
    }

    /// <summary>
    /// Raios de luz: as áreas claras (mais uma fonte de luz na origem) são borradas em direção à origem, num quarto da resolução,
    /// e somadas à imagem em modo tela.
    /// </summary>
    private static void GodRays(byte[] px, int w, int h, double a, double ts, double ox, double oy)
    {
        int sw = Math.Max(16, w / 4), sh = Math.Max(16, h / 4);
        var small = new float[sw * sh * 3];
        double ocx = (ox + 0.04 * Math.Sin(ts * 0.7)) * sw, ocy = (oy + 0.03 * Math.Cos(ts * 0.5)) * sh;
        Parallel.For(0, sh, y =>
        {
            var sy = Math.Min(h - 1, (int)((y + 0.5) * h / sh));
            for (var x = 0; x < sw; x++)
            {
                var i = (sy * w + Math.Min(w - 1, (int)((x + 0.5) * w / sw))) * 4;
                var l = (0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]) / 255;
                var f = SmoothStep(0.5, 0.9, l) / 255.0;
                double dx = (x - ocx) / sh, dy = (y - ocy) / sh;
                var sun = Math.Exp(-(dx * dx + dy * dy) / 0.012) * 1.6 * a;
                var o = (y * sw + x) * 3;
                small[o] = (float)(px[i + 2] * f + sun * 1.0);
                small[o + 1] = (float)(px[i + 1] * f + sun * 0.92);
                small[o + 2] = (float)(px[i] * f + sun * 0.75);
            }
        });

        var rays = new float[sw * sh * 3];
        const int N = 28;
        Parallel.For(0, sh, y =>
        {
            for (var x = 0; x < sw; x++)
            {
                double vx = ocx - x, vy = ocy - y;
                double r = 0, g = 0, b = 0, wt = 1;
                for (var k = 0; k < N; k++)
                {
                    var t = k / (double)N * 0.92;
                    int sx = Math.Clamp((int)(x + vx * t), 0, sw - 1), syy = Math.Clamp((int)(y + vy * t), 0, sh - 1);
                    var o = (syy * sw + sx) * 3;
                    r += small[o] * wt; g += small[o + 1] * wt; b += small[o + 2] * wt;
                    wt *= 0.94;
                }
                var shimmer = 0.82 + 0.18 * Math.Sin(Math.Atan2(vy, vx) * 24 + ts * 2.5);
                var gain = 2.6 * shimmer / N;
                var q = (y * sw + x) * 3;
                rays[q] = (float)(r * gain); rays[q + 1] = (float)(g * gain); rays[q + 2] = (float)(b * gain);
            }
        });

        var k2 = Math.Min(1.0, a * 1.2);
        Rows(h, y =>
        {
            var fy = Math.Clamp((y + 0.5) * sh / h - 0.5, 0, sh - 1.001);
            var j = (int)fy;
            var ty = fy - j;
            for (var x = 0; x < w; x++)
            {
                var fx = Math.Clamp((x + 0.5) * sw / w - 0.5, 0, sw - 1.001);
                var i0 = (int)fx;
                var tx = fx - i0;
                var i = (y * w + x) * 4;
                for (var c = 0; c < 3; c++)
                {
                    var a0 = rays[(j * sw + i0) * 3 + c] + (rays[(j * sw + i0 + 1) * 3 + c] - rays[(j * sw + i0) * 3 + c]) * tx;
                    var a1 = rays[((j + 1) * sw + i0) * 3 + c] + (rays[((j + 1) * sw + i0 + 1) * 3 + c] - rays[((j + 1) * sw + i0) * 3 + c]) * tx;
                    var add = Math.Min(255, (a0 + (a1 - a0) * ty) * 255 * k2);
                    var ch = 2 - c; // BGRA: R = +2
                    px[i + ch] = ToByte(255 - (255 - px[i + ch]) * (255 - add) / 255);
                }
            }
        });
    }

    /// <summary>Varredura de luz: uma faixa diagonal brilhante cruza o quadro, com um filete mais fino logo atrás.</summary>
    private static void LightSweep(byte[] px, int w, int h, double a, double ts, int seed)
    {
        const double Ang = 0.55;
        double dx = Math.Cos(Ang), dy = Math.Sin(Ang);
        var span = Math.Abs(w * dx) + Math.Abs(h * dy);
        var p = (ts * 0.32 + Hash(seed, 1) * 0.3) % 1.6 - 0.3;
        var cx = w / 2.0;
        var cy = h / 2.0;
        var c = new Rgb(255, 248, 225);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var u = ((x - cx) * dx + (y - cy) * dy) / span + 0.5;
                var d = u - p;
                var band = Math.Exp(-d * d / 0.0049) + 0.6 * Math.Exp(-(d + 0.1) * (d + 0.1) / 0.00018);
                if (band < 0.01) continue;
                Screen(px, (y * w + x) * 4, c, Math.Min(1, band * a * 0.9));
            }
        });
    }

    /// <summary>Flash: clarões em instantes sorteados (com a semente) que decaem rápido, com uma segunda piscada curta.</summary>
    private static void Flash(byte[] px, double a, double ts, int seed)
    {
        const double Period = 1.4;
        var k = (int)Math.Floor(ts / Period);
        double env = 0;
        for (var kk = Math.Max(0, k - 1); kk <= k; kk++)
        {
            var dt = ts - (kk * Period + (0.3 + 0.2 * (Hash(kk, seed + 9) - 0.5)) * Period);
            if (dt < 0) continue;
            env = Math.Max(env, Math.Exp(-dt * 5.5));
            if (dt > 0.12) env = Math.Max(env, 0.6 * Math.Exp(-(dt - 0.12) * 5.5));
        }
        if (env < 0.004) return;
        BlendAll(px, White, Math.Min(1, env * a * 1.1));
    }

    // ------------------------------------------------------------------ sinal digital

    private static byte[] Digital(byte[] px, int w, int h, int style, double a, double ts, int seed)
    {
        switch (style)
        {
            case 0: DigitalNoise(px, w, h, a, ts, seed); return px;
            case 1: return SignalInterference(px, w, h, a, ts, seed);
            case 2: return TubeScreen(px, w, h, a, ts);
            default: return DataCorruption(px, w, h, a, ts, seed);
        }
    }

    /// <summary>Ruído digital: granulado de TV fora do ar e rajadas de blocos coloridos em faixas aleatórias.</summary>
    private static void DigitalNoise(byte[] px, int w, int h, double a, double ts, int seed)
    {
        var step = (int)Math.Floor(ts * 12);
        EffectProcessor.NoiseFx(px, w, h, a * 0.4, step + seed * 1009L);
        var blk = Math.Max(2, h / 270);
        var bands = 3 + (int)(6 * a);
        for (var j = 0; j < bands; j++)
        {
            if (Hash(step * 31 + j, seed + 11) > 0.3 + 0.6 * a) continue;
            var y0 = (int)(Hash(step, seed + 20 + j) * h);
            var bh = (int)((0.01 + 0.06 * Hash(step, seed + 40 + j)) * h) + blk;
            var density = 0.25 + 0.6 * a;
            for (var yy = y0; yy < Math.Min(h, y0 + bh); yy += blk)
            {
                for (var xx = 0; xx < w; xx += blk)
                {
                    var hv = Hash(xx / blk + yy / blk * 977, step * 13 + j + seed * 101);
                    if (hv > density) continue;
                    var c = HueRgb(Hash(xx / blk, yy + step) * 360);
                    var br = 0.4 + 0.6 * Hash(yy / blk, xx + step * 3);
                    FillRect(px, w, h, xx, yy, xx + blk, yy + blk, new Rgb(c.R * br, c.G * br, c.B * br), 0.45 + 0.5 * a);
                }
            }
        }
    }

    /// <summary>Interferência de sinal: linhas rasgadas e deslocadas, barra de ruído rolando, chuvisco e cores separadas.</summary>
    private static byte[] SignalInterference(byte[] px, int w, int h, double a, double ts, int seed)
    {
        var dst = (byte[])px.Clone();
        var jitter = (int)(Smooth(ts * 40, seed + 5) * 0.004 * w * a);
        for (var y = 0; y < h; y++)
        {
            var env = Smooth(y * 0.012 + ts * 3, seed + 3);
            var burst = Math.Max(0, env - 0.3) / 0.7;
            var off = (int)(Smooth(y * 0.35 + ts * 24, seed + 4) * burst * 0.1 * w * a * 1.6) + jitter;
            if (off != 0) ShiftRows(px, dst, w, h, y, y + 1, off);
        }
        // Barra de ruído que rola pela imagem.
        double barY = (ts * 0.18 % 1.3 - 0.15) * h, barH = 0.14 * h;
        for (var y = Math.Max(0, (int)barY); y < Math.Min(h, (int)(barY + barH)); y++)
        {
            var win = Math.Sin(Math.PI * (y - barY) / barH);
            var f = 1 - a * 0.35 * win;
            for (var i = y * w * 4; i < (y + 1) * w * 4; i += 4)
            {
                dst[i] = (byte)(dst[i] * f);
                dst[i + 1] = (byte)(dst[i + 1] * f);
                dst[i + 2] = (byte)(dst[i + 2] * f);
            }
        }
        EffectProcessor.NoiseFx(dst, w, h, a * 0.28, (long)(ts * 30) + seed);
        var step = (int)Math.Floor(ts * 15);
        for (var j = 0; j < 4; j++)
        {
            if (Hash(step, seed + 70 + j) > a * 0.8) continue;
            var y = (int)(Hash(step, seed + 80 + j) * h);
            FillRect(dst, w, h, 0, y, w, y + Math.Max(1, h / 270), White, 0.35 + 0.3 * a);
        }
        return ChannelShift(dst, w, h, Math.Max(1, (int)Math.Round(0.004 * w * a)), 0);
    }

    /// <summary>Tela de tubo: o quadro abaulado com cantos escuros, linhas de varredura, vinheta e leve cintilação.</summary>
    private static byte[] TubeScreen(byte[] px, int w, int h, double a, double ts)
    {
        var k = 0.22 * a;
        var norm = 1 / (1 + 0.6 * k);
        var dst = Warp(px, w, h, (x, y) =>
        {
            double u = (x + 0.5) / w * 2 - 1, v = (y + 0.5) / h * 2 - 1;
            var f = (1 + k * (u * u + v * v)) * norm;
            return ((u * f + 1) / 2 * w - 0.5, (v * f + 1) / 2 * h - 0.5);
        }, black: true);
        Scanlines(dst, w, h, 0.22 * a, Math.Max(2, h / 180));
        EffectProcessor.VignetteFx(dst, w, h, a * 0.7, 0.4);
        dst = ChannelShift(dst, w, h, a > 0.25 ? Math.Max(1, (int)(w * 0.0012 * a)) : 0, 0);
        var flick = 1 + 0.03 * Smooth(ts * 30, 7) * a;
        Multiply(dst, flick, flick, flick);
        return dst;
    }

    /// <summary>Corrupção de dados: macroblocos copiados de outro lugar, repetidos ou com cores trocadas, e rastros de pixels esticados.</summary>
    private static byte[] DataCorruption(byte[] px, int w, int h, double a, double ts, int seed)
    {
        var step = (int)Math.Floor(ts * 8);
        var dst = (byte[])px.Clone();
        var blk = Math.Max(8, h / 54);
        var prob = 0.05 + 0.25 * a;
        for (var by = 0; by < h; by += blk)
        {
            for (var bx = 0; bx < w; bx += blk)
            {
                var id = bx / blk + by / blk * 977;
                if (Hash(id, step * 17 + seed * 131) > prob) continue;
                var mode = (int)(Hash(id, step + seed + 3) * 3);
                var bw = Math.Min(blk, w - bx);
                var bh = Math.Min(blk, h - by);
                if (mode == 0)
                {
                    var sx = Math.Clamp(bx + (int)((Hash(id, step + 8) * 2 - 1) * 5) * blk, 0, w - bw);
                    var sy = Math.Clamp(by + (int)((Hash(id, step + 9) * 2 - 1) * 4) * blk, 0, h - bh);
                    for (var y = 0; y < bh; y++) Buffer.BlockCopy(px, ((sy + y) * w + sx) * 4, dst, ((by + y) * w + bx) * 4, bw * 4);
                }
                else if (mode == 1)
                {
                    for (var y = 0; y < bh; y++)
                    {
                        var s = ((by + y) * w + bx) * 4;
                        for (var x = 1; x < bw; x++) Buffer.BlockCopy(px, s, dst, s + x * 4, 4);
                    }
                }
                else
                {
                    for (var y = 0; y < bh; y++)
                    {
                        for (var x = 0; x < bw; x++)
                        {
                            var i = ((by + y) * w + bx + x) * 4;
                            dst[i] = (byte)(px[i + 2] & 0xC0);
                            dst[i + 1] = (byte)(px[i + 1] & 0xE0);
                            dst[i + 2] = (byte)(px[i] & 0xC0);
                        }
                    }
                }
            }
        }
        for (var j = 0; j < 1 + (int)(4 * a); j++)
        {
            if (Hash(step, seed + 60 + j) > 0.35 + 0.6 * a) continue;
            var y0 = (int)(Hash(step, seed + 100 + j) * h);
            var x0 = (int)(Hash(step, seed + 120 + j) * w);
            var len = (int)((0.15 + 0.5 * Hash(step, seed + 140 + j)) * w);
            var rows = Math.Max(2, blk / 2);
            for (var y = y0; y < Math.Min(h, y0 + rows); y++)
            {
                var s = (y * w + x0) * 4;
                for (var x = x0; x < Math.Min(w, x0 + len); x++) Buffer.BlockCopy(px, s, dst, (y * w + x) * 4, 4);
            }
        }
        return dst;
    }
}
