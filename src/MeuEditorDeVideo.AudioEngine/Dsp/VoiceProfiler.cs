// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Effects;

namespace MeuEditorDeVideo.AudioEngine.Dsp;

/// <summary>
/// Mede o áudio de um clipe de voz (48 kHz estéreo) em janelas de 50 ms: nível geral e energia em três faixas (graves até 120 Hz,
/// corpo de 150 a 1000 Hz, presença de 2 a 5 kHz). Depois de <see cref="Add"/> em blocos, <see cref="Result"/> resume ruído de fundo,
/// nível e dinâmica da fala, rumor de baixa frequência, equilíbrio tonal e reverberação da sala. Não guarda as amostras.
/// </summary>
public sealed class VoiceProfiler
{
    private const int Rate = 48000;
    private const int Window = Rate / 20; // 50 ms
    private const double WindowSeconds = 0.05;

    private readonly Biquad _lowPass = Biquad.LowPass(120, 0.707, Rate);
    private readonly Biquad _bodyHigh = Biquad.HighPass(150, 0.707, Rate);
    private readonly Biquad _bodyLow = Biquad.LowPass(1000, 0.707, Rate);
    private readonly Biquad _presHigh = Biquad.HighPass(2000, 0.707, Rate);
    private readonly Biquad _presLow = Biquad.LowPass(5000, 0.707, Rate);

    private readonly List<double> _levelDb = [];
    private readonly List<(double Low, double Body, double Pres, double Total)> _bands = [];
    private double _total, _low, _body, _pres;
    private int _inWindow;

    public void Add(ReadOnlySpan<float> stereo)
    {
        for (var i = 0; i + 1 < stereo.Length; i += 2)
        {
            double x = (stereo[i] + stereo[i + 1]) * 0.5;
            _total += x * x;
            var l = _lowPass.ProcessMono(x);
            var b = _bodyLow.ProcessMonoRight(_bodyHigh.ProcessMono(x));
            var p = _presLow.ProcessMonoRight(_presHigh.ProcessMono(x));
            _low += l * l;
            _body += b * b;
            _pres += p * p;
            if (++_inWindow == Window) Close();
        }
    }

    private void Close()
    {
        _levelDb.Add(10 * Math.Log10(Math.Max(1e-12, _total / Window)));
        _bands.Add((_low / Window, _body / Window, _pres / Window, _total / Window));
        _total = _low = _body = _pres = 0;
        _inWindow = 0;
    }

    private static double Percentile(List<double> sorted, double q) =>
        sorted.Count == 0 ? double.NegativeInfinity : sorted[Math.Clamp((int)Math.Round(q * (sorted.Count - 1)), 0, sorted.Count - 1)];

    public VoiceProfile Result()
    {
        var neutral = new VoiceProfile(-90, -90, 0, -10, 10, 0.3, false);
        if (_levelDb.Count < 20) return neutral; // menos de 1 s de áudio
        var sorted = _levelDb.OrderBy(v => v).ToList();
        var noise = Percentile(sorted, 0.10);
        var speech = Percentile(sorted, 0.90);
        if (speech - noise < 6 || speech < -60) return neutral with { NoiseFloorDb = noise, SpeechLevelDb = speech };

        // Rumor: parte da energia abaixo de 120 Hz nos 30 % mais quietos.
        var quiet = Enumerable.Range(0, _levelDb.Count).OrderBy(i => _levelDb[i]).Take(Math.Max(1, _levelDb.Count * 3 / 10)).ToList();
        var rumble = quiet.Average(i => _bands[i].Total > 0 ? Math.Min(1, _bands[i].Low / _bands[i].Total) : 0);

        // Fala: janelas bem acima do ruído.
        var voiced = Enumerable.Range(0, _levelDb.Count).Where(i => _levelDb[i] > noise + 6).ToList();
        var loud = voiced.OrderByDescending(i => _levelDb[i]).Take(Math.Max(1, voiced.Count * 3 / 10)).ToList();
        var body = loud.Sum(i => _bands[i].Body);
        var pres = loud.Sum(i => _bands[i].Pres);
        var tone = body > 0 && pres > 0 ? 10 * Math.Log10(pres / body) : -10;
        var voicedSorted = voiced.Select(i => _levelDb[i]).OrderBy(v => v).ToList();
        var dynamic = Percentile(voicedSorted, 0.90) - Percentile(voicedSorted, 0.25);

        return new VoiceProfile(noise, speech, Math.Clamp(rumble, 0, 1), Math.Clamp(tone, -40, 20), Math.Clamp(dynamic, 0, 40),
            Reverberance(noise, speech), HasSpeech: true);
    }

    /// <summary>
    /// Reverberação pelo tempo de queda do som depois das palavras: a partir de um pico de fala que começa a cair, conta quantas
    /// janelas de 50 ms levam para o nível cair 15 dB (se a queda for interrompida pela próxima palavra, ignora) e converte para
    /// um tempo de reverberação estimado (T60 = 4 × o tempo dos 15 dB). Sala seca dá ~0,2 s (o mínimo que a janela mede); sala que
    /// ecoa, 0,6 s ou mais. Sem quedas medíveis (fala contínua), devolve um valor médio.
    /// </summary>
    private double Reverberance(double noise, double speech)
    {
        var t60s = new List<double>();
        for (var i = 0; i + 2 < _levelDb.Count && t60s.Count < 60; i++)
        {
            var peak = _levelDb[i];
            if (peak < speech - 6 || _levelDb[i + 1] > peak - 1.5 || peak - 15 < noise + 3) continue;
            var k = 1;
            var interrupted = false;
            while (i + k < _levelDb.Count && _levelDb[i + k] > peak - 15 && k <= 24)
            {
                if (_levelDb[i + k] > _levelDb[i + k - 1] + 3) { interrupted = true; break; }
                k++;
            }
            if (interrupted || k > 24 || i + k >= _levelDb.Count) continue;
            t60s.Add(4 * k * WindowSeconds);
            i += k;
        }
        if (t60s.Count < 3) return 0.3;
        t60s.Sort();
        return Math.Clamp((t60s[t60s.Count / 2] - 0.25) / 0.9, 0, 1);
    }
}
