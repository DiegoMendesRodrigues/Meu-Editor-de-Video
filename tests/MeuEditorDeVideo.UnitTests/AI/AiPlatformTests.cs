// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Escolha do provedor de execução dos modelos por sistema operacional (RF167).</summary>
public sealed class AiPlatformTests
{
    [Theory]
    [InlineData(AiOs.Windows, AiProvider.DirectMl)]
    [InlineData(AiOs.Linux, AiProvider.Cpu)]
    public void Provedor_de_GPU_por_sistema(AiOs os, AiProvider esperado) =>
        Assert.Equal(esperado, AiPlatform.GpuProvider(os));

    [Theory]
    [InlineData(AiOs.Windows, AiDevice.Gpu, true, AiProvider.DirectMl)]
    [InlineData(AiOs.Linux, AiDevice.Gpu, true, AiProvider.Cpu)]
    [InlineData(AiOs.Windows, AiDevice.Cpu, true, AiProvider.Cpu)] // o usuário escolheu CPU
    [InlineData(AiOs.Windows, AiDevice.Gpu, false, AiProvider.Cpu)] // modelo sem suporte a GPU
    public void Escolha_do_provedor_da_sessao(AiOs os, AiDevice pedido, bool modeloAceitaGpu, AiProvider esperado) =>
        Assert.Equal(esperado, AiPlatform.Choose(os, pedido, modeloAceitaGpu));

    [Fact]
    public void No_Linux_a_GPU_pedida_vira_CPU_e_o_sistema_informa_que_nao_ha_GPU()
    {
        Assert.Equal(AiDevice.Cpu, AiPlatform.EffectiveDevice(AiOs.Linux, AiDevice.Gpu));
        Assert.Equal(AiDevice.Gpu, AiPlatform.EffectiveDevice(AiOs.Windows, AiDevice.Gpu));
        Assert.Equal(AiDevice.Cpu, AiPlatform.EffectiveDevice(AiOs.Windows, AiDevice.Cpu));
    }

    [Fact]
    public void Nomes_e_rotulos_por_sistema()
    {
        Assert.Equal("GPU (DirectML)", AiPlatform.GpuLabel(AiOs.Windows));
        Assert.Equal("GPU", AiPlatform.GpuLabel(AiOs.Linux));
        Assert.Equal("windows", AiPlatform.Tag(AiOs.Windows));
        Assert.Equal("linux", AiPlatform.Tag(AiOs.Linux));
    }

    [Fact]
    public void Sistema_atual_e_coerente()
    {
        Assert.Equal(AiPlatform.GpuAvailable, AiPlatform.EffectiveDevice(AiDevice.Gpu) == AiDevice.Gpu);
        Assert.Equal(AiDevice.Cpu, AiPlatform.EffectiveDevice(AiDevice.Cpu));
        Assert.Equal(OperatingSystem.IsWindows() ? AiOs.Windows : AiOs.Linux, AiPlatform.CurrentOs);
    }
}
