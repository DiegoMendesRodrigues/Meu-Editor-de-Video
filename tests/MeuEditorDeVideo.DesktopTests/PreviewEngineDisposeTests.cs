// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.RenderingEngine;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Depois de descartado, o motor de pré-visualização ignora chamadas tardias. A avaliação do hardware roda em segundo
/// plano e, se terminava depois de a página do editor fechar, chamava SetPreviewSize num motor descartado: a
/// ObjectDisposedException ficava numa tarefa sem dono e aparecia no log como exceção não observada.
/// </summary>
public sealed class PreviewEngineDisposeTests
{
    [Fact]
    public void Chamadas_tardias_depois_do_Dispose_nao_lancam()
    {
        using var fx = new TimelineFixture();
        var engine = fx.Services.GetRequiredService<PreviewEngine>();
        engine.Dispose();

        var ex = Record.Exception(() =>
        {
            engine.SetPreviewSize(640, 360);
            engine.CompareMode = true;
            engine.Seek(MeuEditorDeVideo.Domain.Time.MediaTime.Zero);
            engine.Dispose();
        });

        Assert.Null(ex);
    }
}
