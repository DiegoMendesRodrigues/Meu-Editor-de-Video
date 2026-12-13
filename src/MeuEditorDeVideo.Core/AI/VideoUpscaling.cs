// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI;

/// <summary>Executável de linha de comando do FFmpeg que acompanha o aplicativo (nulo quando não existe).</summary>
public interface IFfmpegCli
{
    string? Path { get; }
}

/// <summary>Um modelo de ampliação, descrito para o usuário: o que faz, quando usar e quanto deve demorar neste computador.</summary>
/// <param name="Id">Id no catálogo de modelos.</param>
/// <param name="WhenToUse">Para que tipo de vídeo serve.</param>
/// <param name="Installed">O modelo está instalado.</param>
/// <param name="Recommended">É o indicado para este computador e este vídeo.</param>
/// <param name="EstimateSeconds">Tempo estimado, em segundos, para ampliar o trecho escolhido neste computador (0 = sem estimativa).</param>
public sealed record UpscaleOption(string Id, string Name, string WhenToUse, bool Installed, bool Recommended, double EstimateSeconds);

/// <summary>O computador visto pela recomendação de modelo.</summary>
/// <param name="GpuName">Nome da placa de vídeo; vazio quando não há.</param>
/// <param name="VideoMemoryGb">Memória de vídeo em GB (0 = desconhecida).</param>
/// <param name="GpuInUse">A IA usará a placa de vídeo (configuração ligada e sistema com suporte).</param>
public sealed record UpscaleHardware(string GpuName, double VideoMemoryGb, bool Dedicated, bool GpuInUse, double MemoryGb);

/// <summary>Trabalho de ampliação: o trecho <paramref name="StartSeconds"/>…+<paramref name="DurationSeconds"/> do arquivo.</summary>
/// <param name="Fit4K">Limita a saída a 3840×2160 (mantendo a proporção); desligado, amplia sempre 4×.</param>
public sealed record UpscaleJob(string InputPath, string OutputPath, string ModelId, int Width, int Height, double Fps,
    double StartSeconds, double DurationSeconds, bool Fit4K);

/// <summary>Ampliação de vídeo por IA (super-resolução 4×): gera um novo arquivo, quadro a quadro, com o áudio original.</summary>
public interface IVideoUpscaleService
{
    /// <summary>Há ao menos um modelo de ampliação instalado e o FFmpeg está disponível.</summary>
    bool IsAvailable { get; }

    /// <summary>O computador usado na recomendação (placa de vídeo, memória).</summary>
    UpscaleHardware Hardware { get; }

    /// <summary>Os modelos de ampliação, com a recomendação e a estimativa de tempo para um vídeo de <paramref name="width"/>×<paramref name="height"/>.</summary>
    IReadOnlyList<UpscaleOption> Describe(int width, int height, double fps, double seconds);

    /// <summary>Tamanho final da saída para a entrada dada.</summary>
    (int Width, int Height) OutputSize(int width, int height, bool fit4K);

    Task UpscaleAsync(UpscaleJob job, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
