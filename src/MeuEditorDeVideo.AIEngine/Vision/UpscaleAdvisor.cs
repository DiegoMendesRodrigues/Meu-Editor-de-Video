// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Abstractions;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Perfil de um modelo de ampliação: o que serve, o tamanho do bloco e o custo medido (microssegundos por pixel de entrada, na CPU).
/// Os custos vêm de medições em CPU e servem só para estimar tempo; na placa de vídeo o ganho é uma estimativa.
/// </summary>
public sealed record UpscaleProfile(string Id, string Name, string WhenToUse, int Tile, double CpuMicrosPerPixel, double MinVideoMemoryGb);

/// <summary>Recomendação do modelo de ampliação e estimativa de tempo conforme o hardware (puro, sem E/S: testável).</summary>
public static class UpscaleAdvisor
{
    public const string FastId = "realesr-general-x4v3", FullId = "realesrgan-x4plus", AnimeId = "apisr-grl-x4";

    public static IReadOnlyList<UpscaleProfile> Profiles { get; } =
    [
        new(FastId, "Real-ESRGAN rápido", "O mais rápido. Bom para vídeos comuns, comprimidos ou de baixa resolução, e para computadores sem placa de vídeo dedicada.", 256, 16, 2),
        new(FullId, "Real-ESRGAN completo", "A melhor fidelidade em fotos e vídeos reais, mas o mais lento e pesado. Indicado para placa de vídeo dedicada.", 256, 100, 6),
        new(AnimeId, "APISR (anime e animação)", "Feito para anime, desenhos e gráficos de traços limpos. Em vídeo real tende a deixar o aspecto pintado.", 192, 42, 4),
    ];

    /// <summary>Fator de aceleração estimado da GPU sobre a CPU (não medido): dedicada ≈ 12×, integrada ≈ 3×.</summary>
    public static double GpuSpeedup(GpuInfo? gpu) => gpu is null ? 1 : gpu.Dedicated ? 12 : 3;

    /// <summary>O modelo indicado: completo só com GPU dedicada e memória de vídeo suficiente; senão o rápido.</summary>
    public static string Recommend(HardwareInfo hardware, bool gpuInUse)
    {
        var gpu = hardware.BestGpu;
        var gb = gpu is null ? 0 : gpu.VideoMemoryBytes / 1073741824.0;
        // Memória de vídeo desconhecida (0) em placa dedicada: trata como suficiente para o modelo intermediário, não para o completo.
        if (gpuInUse && gpu is { Dedicated: true } && gb >= FullMinGb) return FullId;
        return FastId;
    }

    private static double FullMinGb => Profiles.First(p => p.Id == FullId).MinVideoMemoryGb;

    /// <summary>Tamanho final: 4× a entrada; com <paramref name="fit4K"/>, limitado a 3840×2160 (proporção mantida), sempre com dimensões pares.</summary>
    public static (int Width, int Height) OutputSize(int width, int height, bool fit4K)
    {
        double scale = 4;
        if (fit4K) scale = Math.Min(scale, Math.Min(3840.0 / width, 2160.0 / height));
        scale = Math.Max(scale, 1);
        return (Even(width * scale), Even(height * scale));
    }

    private static int Even(double v) => Math.Max(2, (int)Math.Round(v / 2) * 2);

    /// <summary>Segundos estimados para ampliar <paramref name="frames"/> quadros de <paramref name="width"/>×<paramref name="height"/>.</summary>
    public static double EstimateSeconds(UpscaleProfile profile, int width, int height, double frames, GpuInfo? gpuInUse) =>
        profile.CpuMicrosPerPixel * 1e-6 * width * height * frames / GpuSpeedup(gpuInUse);
}
