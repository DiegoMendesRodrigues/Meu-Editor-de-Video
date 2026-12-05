// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>
/// Política local-first: se existe equivalente local instalado, a operação roda no computador (sem custo, sem envio). Faltando o
/// modelo local, oferece instalar ou usar a nuvem. Sem equivalente local, só a nuvem atende. Nunca decide enviar sozinha.
/// </summary>
public sealed class AiExecutionPlanner(IModelRegistry local, ISettingsService settings) : IAiExecutionPlanner
{
    /// <summary>Capacidade da nuvem → capacidade local equivalente (só onde o aplicativo tem implementação local).</summary>
    private static readonly Dictionary<string, ModelCapability> LocalEquivalent = new(StringComparer.Ordinal)
    {
        [CloudCapabilities.SpeechToText] = ModelCapability.SpeechRecognition,
        [CloudCapabilities.BackgroundRemoval] = ModelCapability.PersonSegmentation,
        [CloudCapabilities.TextGeneration] = ModelCapability.HelpAssistant,
    };

    public AiExecutionPlan Plan(AiOperationRequest request)
    {
        var cloudOn = settings.Current.CloudAi.Enabled;
        if (!LocalEquivalent.TryGetValue(request.CapabilityId, out var capability))
            return new AiExecutionPlan(request.CapabilityId, AiExecutionRoute.CloudOnly, null, cloudOn,
                [cloudOn ? "no-local-equivalent" : "no-local-equivalent;cloud-disabled"]);

        if (local.IsAvailable(capability))
            return new AiExecutionPlan(request.CapabilityId, AiExecutionRoute.Local, capability.ToString(), cloudOn && request.UserWantsCloud,
                ["local-available;no-cost;no-upload"]);

        return new AiExecutionPlan(request.CapabilityId, AiExecutionRoute.LocalModelMissing, capability.ToString(), cloudOn,
            [cloudOn ? "install-local-model-or-use-cloud" : "install-local-model"]);
    }
}
