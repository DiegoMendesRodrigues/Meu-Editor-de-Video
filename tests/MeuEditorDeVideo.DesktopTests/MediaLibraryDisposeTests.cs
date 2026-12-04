// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Runtime.CompilerServices;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.ViewModels;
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

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference Biblioteca, WeakReference Linha, WeakReference Monitor) AbrirESairDoEditor(IServiceProvider services)
    {
        var editor = services.GetRequiredService<EditorViewModel>();
        editor.OnNavigatedTo();
        var refs = (new WeakReference(editor.Library), new WeakReference(editor.Timeline), new WeakReference(editor.Preview));
        editor.OnNavigatedFrom();
        return refs;
    }

    /// <summary>
    /// Sair da página do editor não pode deixar biblioteca, linha do tempo e monitor na memória: nem o contêiner de serviços
    /// (a biblioteca é criada fora dele) nem uma assinatura de evento esquecida. A avaliação do hardware do monitor roda em
    /// segundo plano e segura o objeto por alguns segundos, por isso o teste espera a coleta em vez de olhar uma vez só.
    /// </summary>
    [Fact]
    public void Sair_do_editor_libera_biblioteca_linha_do_tempo_e_monitor()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var (biblioteca, linha, monitor) = Ui.Run(() => AbrirESairDoEditor(fx.Services));

        var espera = System.Diagnostics.Stopwatch.StartNew();
        while (espera.Elapsed < TimeSpan.FromSeconds(40) && (biblioteca.IsAlive || linha.IsAlive || monitor.IsAlive))
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(250);
        }

        Assert.False(biblioteca.IsAlive, "a biblioteca de mídias continua na memória");
        Assert.False(linha.IsAlive, "a linha do tempo continua na memória");
        Assert.False(monitor.IsAlive, "o monitor de pré-visualização continua na memória");
    }
}
