// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Infrastructure.Hardware;

namespace MeuEditorDeVideo.UnitTests.Infrastructure;

public sealed class HardwareParsingTests
{

    [Fact]
    public void Meminfo_do_Linux_traz_total_e_disponivel()
    {
        const string texto = "MemTotal:       16318348 kB\nMemFree:          812340 kB\nMemAvailable:   10234567 kB\nBuffers:          123 kB\n";

        var (total, disponivel) = HardwareParsing.ParseMeminfo(texto);

        Assert.Equal(16318348L * 1024, total);
        Assert.Equal(10234567L * 1024, disponivel);
    }

    [Fact]
    public void Meminfo_sem_MemAvailable_usa_MemFree_e_texto_invalido_da_zero()
    {
        Assert.Equal((4096L * 1024, 1024L * 1024), HardwareParsing.ParseMeminfo("MemTotal: 4096 kB\nMemFree: 1024 kB"));
        Assert.Equal((0L, 0L), HardwareParsing.ParseMeminfo("lixo\n: x"));
    }

    [Fact]
    public void Cpuinfo_do_Linux_traz_o_primeiro_model_name()
    {
        const string x86 = "processor\t: 0\nvendor_id\t: GenuineIntel\nmodel name\t: Intel(R) Core(TM) i7-9700K   CPU @ 3.60GHz\ncpu MHz\t\t: 3600\nprocessor\t: 1\nmodel name\t: Outro\n";
        const string arm = "processor\t: 0\nBogoMIPS\t: 108.00\nHardware\t: BCM2711\nModel\t\t: Raspberry Pi 4\n";

        Assert.Equal("Intel(R) Core(TM) i7-9700K CPU @ 3.60GHz", HardwareParsing.ParseCpuInfoModelName(x86));
        Assert.Equal("BCM2711", HardwareParsing.ParseCpuInfoModelName(arm));
        Assert.Equal("", HardwareParsing.ParseCpuInfoModelName("nada"));
    }

    [Fact]
    public void Numeros_do_sysfs_sao_interpretados()
    {
        Assert.Equal(17179869184L, HardwareParsing.ParseNumber("17179869184\n"));
        Assert.Equal(8573157376L, HardwareParsing.ParseNumber("8573157376"));
        Assert.Equal(0, HardwareParsing.ParseNumber("erro"));
    }

    [Theory]
    [InlineData("0x10de\n", "NVIDIA")]
    [InlineData("0x1002", "AMD")]
    [InlineData("0x8086", "Intel")]
    [InlineData("0xffff", null)]
    public void Fabricante_pelo_id_PCI(string id, string? esperado) =>
        Assert.Equal(esperado, HardwareParsing.PciVendorName(id));

    [Fact]
    public void Nome_da_placa_Linux_inclui_fabricante_e_dispositivo()
    {
        Assert.Equal("NVIDIA GPU [0x2484]", HardwareParsing.GpuNameFromPci("0x10de\n", "0x2484\n"));
        Assert.Equal("Fabricante 0xabcd GPU", HardwareParsing.GpuNameFromPci("0xabcd", ""));
    }

    [Theory]
    [InlineData("8 GB", 8L << 30)]
    [InlineData("1536 MB", 1536L << 20)]
    [InlineData("desconhecido", 0L)]
    [InlineData(null, 0L)]
    public void Tamanhos_em_texto_viram_bytes(string? texto, long esperado) =>
        Assert.Equal(esperado, HardwareParsing.ParseSize(texto));

    [Fact]
    public void Memoria_do_sistema_atual_e_plausivel()
    {
        var (total, _) = SystemMemory.Read();

        Assert.True(total > 0);
        Assert.True(SystemMemory.AvailableBytes() >= 0);
    }
}
