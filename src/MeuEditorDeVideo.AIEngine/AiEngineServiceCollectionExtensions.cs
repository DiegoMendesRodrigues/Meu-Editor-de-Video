// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Assistant;
using MeuEditorDeVideo.AIEngine.Models;
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.AIEngine.Speech;
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Help;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.AIEngine;

public static class AiEngineServiceCollectionExtensions
{
    /// <summary>Modelos incluídos no aplicativo (MODNet): pasta <c>ai-models</c> ao lado do executável, somente leitura.</summary>
    public static string BuiltInModelsDirectory => Path.Combine(AppContext.BaseDirectory, "ai-models");

    /// <summary>
    /// Motor de IA local (§8): gerenciador de modelos, sessões ONNX (CPU/GPU) e os serviços de cada recurso.
    /// Tudo roda no computador do usuário; nenhum serviço acessa a rede (RF169).
    /// </summary>
    public static IServiceCollection AddAiEngine(this IServiceCollection services)
    {
        services.AddSingleton<IModelRegistry>(sp =>
            new ModelRegistry(sp.GetRequiredService<IAppPaths>().AiModels, sp.GetService<ILogger<ModelRegistry>>(), BuiltInModelsDirectory));
        services.AddSingleton(sp => new OnnxSessionFactory(sp.GetService<ISettingsService>(), sp.GetService<ILogger<OnnxSessionFactory>>()));
        services.AddSingleton(sp => new MatteCache(Path.Combine(sp.GetRequiredService<IAppPaths>().Cache, "mattes")));
        services.AddSingleton<ISegmentationService, SegmentationService>();
        services.AddSingleton<IFaceLandmarkService, FaceLandmarkService>();
        services.AddSingleton<IFaceAnchorService, FaceAnchorService>();
        services.AddSingleton<IAiFrameProcessor, AiFrameProcessor>();
        services.AddSingleton<ISceneDetectionService, SceneDetectionService>();
        services.AddSingleton<IReframeService, ReframeService>();
        services.AddSingleton<IVideoUpscaleService, VideoUpscaleService>();
        services.AddSingleton<IVideoInpaintService, VideoInpaintService>();
        services.AddSingleton<IMediaAnalysisService, MediaAnalysisService>();
        services.AddSingleton<IImageEnhancementService, ImageEnhancementService>();
        services.AddSingleton<IInteractiveSegmentationService, SmartMaskService>();
        services.AddSingleton<IVoiceActivityService, VoiceActivityService>();
        services.AddSingleton<IVoiceEnhancementService, VoiceEnhancementService>();
        services.AddSingleton<ISpeechRecognitionService, WhisperTranscriber>();
        services.AddSingleton<GenAiAnswerGenerator>();
        services.AddSingleton<IHelpAnswerGenerator>(sp => sp.GetRequiredService<GenAiAnswerGenerator>());
        return services;
    }
}
