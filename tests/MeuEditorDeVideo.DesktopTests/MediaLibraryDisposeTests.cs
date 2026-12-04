// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.ViewModels.Media;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// A biblioteca de mídias é registrada como transitória e descartável: o contêiner a descarta ao encerrar o host, e o
/// editor também a descarta ao sair da página (EditorViewModel.OnNavigatedFrom). O segundo descarte não pode lançar
/// exceção: antes, o encerramento do programa depois de abrir ou criar um projeto registrava ObjectDisposedException.
/// </summary>
public sealed class MediaLibraryDisposeTests
{
    [Fact]
    public void Descartar_a_biblioteca_duas_vezes_nao_lanca()
    {
        using var fx = new TimelineFixture();
        var library = fx.Services.GetRequiredService<MediaLibraryViewModel>();

        library.Dispose();
        var ex = Record.Exception(library.Dispose);

        Assert.Null(ex);
    }

    [Fact]
    public void Encerrar_o_host_depois_de_a_biblioteca_ter_sido_descartada_nao_lanca()
    {
        var fx = new TimelineFixture();
        var library = fx.Services.GetRequiredService<MediaLibraryViewModel>();
        library.Dispose(); // o que o editor faz ao sair da página

        var ex = Record.Exception(fx.Dispose); // o contêiner descarta a mesma instância de novo

        Assert.Null(ex);
    }
}
