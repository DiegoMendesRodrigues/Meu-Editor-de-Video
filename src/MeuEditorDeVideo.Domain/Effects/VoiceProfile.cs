// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>
/// Medidas do áudio de um clipe de voz, tiradas do som original (sem efeitos): servem para calibrar os cenários de voz em vez de
/// usar valores fixos. Tudo vem de análise de sinal local (sem modelo de IA).
/// </summary>
/// <param name="NoiseFloorDb">Nível do ruído de fundo (percentil 10 do nível por janela de 50 ms), em dBFS.</param>
/// <param name="SpeechLevelDb">Nível da fala (percentil 90), em dBFS.</param>
/// <param name="RumbleShare">Parte da energia dos trechos quietos abaixo de 120 Hz (0 a 1): vento, trânsito, ar-condicionado.</param>
/// <param name="ToneDb">Presença (2 a 5 kHz) menos corpo (150 a 1000 Hz) nos trechos de fala, em dB: alto = voz fina, baixo = voz abafada.</param>
/// <param name="DynamicRangeDb">Variação de volume entre os trechos de fala (percentil 90 menos 25), em dB.</param>
/// <param name="Reverberance">Quanto a sala ecoa (0 seco, 1 muito reverberante), pelo tempo de queda do som depois das palavras.</param>
/// <param name="HasSpeech">Há fala clara: a fala passa do ruído em pelo menos 6 dB. Sem isso, as demais medidas não valem.</param>
public sealed record VoiceProfile(double NoiseFloorDb, double SpeechLevelDb, double RumbleShare, double ToneDb, double DynamicRangeDb,
    double Reverberance, bool HasSpeech)
{
    /// <summary>Relação sinal-ruído (dB): fala menos ruído de fundo.</summary>
    public double SnrDb => SpeechLevelDb - NoiseFloorDb;
}

/// <summary>Valores de Clareza, Riqueza e Embelezamento (0 a 100) de um cenário, já calibrados.</summary>
public sealed record VoiceSettings(double Clarity, double Richness, double Beauty);
