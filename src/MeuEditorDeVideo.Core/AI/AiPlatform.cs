// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI;

/// <summary>Sistema operacional para a escolha do provedor de execução dos modelos.</summary>
public enum AiOs
{
    Windows,
    Linux,
}

/// <summary>Provedor de execução do ONNX Runtime (e do ONNX Runtime GenAI).</summary>
public enum AiProvider
{
    Cpu,

    /// <summary>DirectML (Windows).</summary>
    DirectMl,
}

/// <summary>
/// Regras puras, por sistema operacional, de qual provedor executa os modelos de IA (RF167): Windows usa DirectML; Linux
/// usa só a CPU (o pacote padrão do ONNX Runtime não traz provedor de GPU). Sem estado, para poder ser testado em
/// qualquer sistema.
/// </summary>
public static class AiPlatform
{
    /// <summary>Sistema em que o programa está rodando.</summary>
    public static AiOs CurrentOs => OperatingSystem.IsWindows() ? AiOs.Windows : AiOs.Linux;

    /// <summary>Valor de <c>plataformas</c> do catálogo de modelos para o sistema.</summary>
    public static string Tag(AiOs os) => os switch
    {
        AiOs.Windows => "windows",
        _ => "linux",
    };

    /// <summary>Provedor de GPU disponível no sistema, ou <see cref="AiProvider.Cpu"/> se não houver.</summary>
    public static AiProvider GpuProvider(AiOs os) => os switch
    {
        AiOs.Windows => AiProvider.DirectMl,
        _ => AiProvider.Cpu,
    };

    /// <summary>
    /// Provedor para uma sessão: o da GPU só quando o usuário escolheu a GPU, o modelo é compatível e o sistema tem
    /// provedor de GPU; senão, CPU.
    /// </summary>
    public static AiProvider Choose(AiOs os, AiDevice requested, bool modelAllowsGpu) =>
        requested == AiDevice.Gpu && modelAllowsGpu ? GpuProvider(os) : AiProvider.Cpu;

    /// <summary>Dispositivo que de fato será usado para o que o usuário pediu (GPU vira CPU onde não há provedor de GPU).</summary>
    public static AiDevice EffectiveDevice(AiOs os, AiDevice requested) =>
        requested == AiDevice.Gpu && GpuProvider(os) != AiProvider.Cpu ? AiDevice.Gpu : AiDevice.Cpu;

    /// <summary>Há GPU utilizável pelos modelos de IA neste sistema?</summary>
    public static bool GpuAvailable => GpuProvider(CurrentOs) != AiProvider.Cpu;

    /// <summary>Dispositivo efetivo no sistema atual.</summary>
    public static AiDevice EffectiveDevice(AiDevice requested) => EffectiveDevice(CurrentOs, requested);

    /// <summary>Nome do provedor, para mensagens.</summary>
    public static string Name(AiProvider provider) => provider switch
    {
        AiProvider.DirectMl => "DirectML",
        _ => "CPU",
    };

    /// <summary>Nome da GPU nos textos: "GPU (DirectML)" ou "GPU" quando o sistema não tem provedor.</summary>
    public static string GpuLabel(AiOs os) =>
        GpuProvider(os) is var p && p != AiProvider.Cpu ? $"GPU ({Name(p)})" : "GPU";

    /// <summary><see cref="GpuLabel(AiOs)"/> no sistema atual.</summary>
    public static string GpuLabel() => GpuLabel(CurrentOs);
}
