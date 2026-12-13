// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.Abstractions;
using Xunit;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Recomendação do modelo de ampliação por hardware, estimativa de tempo e tamanho de saída.</summary>
public sealed class UpscaleAdvisorTests
{
    private static HardwareInfo Hw(params GpuInfo[] gpus) => new() { Gpus = gpus, TotalMemoryBytes = 16L << 30 };

    [Fact]
    public void Placa_dedicada_com_memoria_suficiente_recomenda_o_modelo_completo()
    {
        var hw = Hw(new GpuInfo("NVIDIA RTX 3070", 8L << 30, true));
        Assert.Equal(UpscaleAdvisor.FullId, UpscaleAdvisor.Recommend(hw, gpuInUse: true));
    }

    [Theory]
    [InlineData(2L << 30, true)]   // dedicada, mas com pouca memória de vídeo
    [InlineData(8L << 30, false)]  // dedicada, mas a IA está no processador
    public void Pouca_memoria_ou_GPU_desligada_recomenda_o_rapido(long vram, bool gpuInUse)
    {
        var hw = Hw(new GpuInfo("Placa", vram, true));
        Assert.Equal(UpscaleAdvisor.FastId, UpscaleAdvisor.Recommend(hw, gpuInUse));
    }

    [Fact]
    public void Sem_placa_ou_integrada_recomenda_o_rapido()
    {
        Assert.Equal(UpscaleAdvisor.FastId, UpscaleAdvisor.Recommend(Hw(), gpuInUse: false));
        Assert.Equal(UpscaleAdvisor.FastId, UpscaleAdvisor.Recommend(Hw(new GpuInfo("Intel UHD", 0, false)), gpuInUse: true));
    }

    [Fact]
    public void Estimativa_cresce_com_o_modelo_e_cai_com_a_placa_dedicada()
    {
        var fast = UpscaleAdvisor.Profiles.First(p => p.Id == UpscaleAdvisor.FastId);
        var full = UpscaleAdvisor.Profiles.First(p => p.Id == UpscaleAdvisor.FullId);
        var cpuFast = UpscaleAdvisor.EstimateSeconds(fast, 1920, 1080, 100, null);
        Assert.True(UpscaleAdvisor.EstimateSeconds(full, 1920, 1080, 100, null) > cpuFast);
        Assert.True(UpscaleAdvisor.EstimateSeconds(fast, 1920, 1080, 100, new GpuInfo("RTX", 8L << 30, true)) < cpuFast);
        Assert.True(UpscaleAdvisor.EstimateSeconds(fast, 3840, 2160, 100, null) > cpuFast);
    }

    [Theory]
    [InlineData(640, 360, true, 2560, 1440)]    // 4× cabe em 4K
    [InlineData(1920, 1080, true, 3840, 2160)]  // 4× passaria de 4K: limitado
    [InlineData(1920, 1080, false, 7680, 4320)] // sem limite: sempre 4×
    [InlineData(1080, 1920, true, 1216, 2160)]  // vertical, proporção mantida e pares
    public void Tamanho_de_saida_respeita_o_limite_de_4K(int w, int h, bool fit, int ew, int eh)
    {
        var (ow, oh) = UpscaleAdvisor.OutputSize(w, h, fit);
        Assert.Equal((ew, eh), (ow, oh));
        Assert.True(ow % 2 == 0 && oh % 2 == 0);
    }
}
