// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.MediaEngine.Playback;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.MediaEngine;

public static class MediaEngineServiceCollectionExtensions
{
    public static IServiceCollection AddMediaEngine(this IServiceCollection services)
    {
        services.AddSingleton<MediaCache>();
        services.AddSingleton<IMediaProbe, MediaProbe>();
        services.AddSingleton<IThumbnailProvider, ThumbnailProvider>();
        services.AddSingleton<IWaveformProvider, WaveformProvider>();
        services.AddSingleton<IProxyService, ProxyService>();
        services.AddSingleton<MeuEditorDeVideo.Core.AI.IFfmpegCli, FfmpegCli>();
        services.AddSingleton<IVideoFrameSourceFactory, VideoFrameSourceFactory>();
        services.AddSingleton<IAudioSampleSourceFactory, AudioSampleSourceFactory>();
        services.AddSingleton(_ => Recording.ScreenRecorderFactory.Create());
        return services;
    }
}
