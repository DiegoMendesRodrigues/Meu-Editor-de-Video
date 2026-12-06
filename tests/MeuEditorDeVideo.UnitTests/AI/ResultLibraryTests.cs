// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.AI;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Biblioteca de resultados das IAs: pasta Library, pastas dos provedores, nome dos arquivos e índice.</summary>
public sealed class ResultLibraryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "biblioteca " + Guid.NewGuid().ToString("N")[..8]);

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }

    [Theory]
    [InlineData("Anthropic (API própria)", "Anthropic API própria")]
    [InlineData("Kie.ai", "Kie ai")]
    [InlineData("fal.ai", "fal ai")]
    [InlineData("  WaveSpeedAI  ", "WaveSpeedAI")]
    [InlineData("***", "Provedor")]
    public void Nome_da_pasta_do_provedor_nao_tem_pontos_nem_caracteres_especiais(string name, string expected) =>
        Assert.Equal(expected, ResultLibrary.ProviderFolderName(name));

    [Fact]
    public void Cria_Library_e_uma_pasta_por_provedor_sem_apagar_o_que_existe()
    {
        var library = new ResultLibrary(() => _root);
        library.EnsureFolders(["Kie.ai", "Runware"]);
        File.WriteAllText(Path.Combine(_root, "Library", "Runware", "x.txt"), "x");
        library.EnsureFolders(["Kie.ai", "Runware"]);

        Assert.True(Directory.Exists(Path.Combine(_root, "Library", "Kie ai")));
        Assert.True(File.Exists(Path.Combine(_root, "Library", "Runware", "x.txt")));
        Assert.Equal("Library", ResultLibrary.FolderName);
    }

    [Fact]
    public void Nome_do_arquivo_troca_barra_e_dois_pontos_e_tira_caracteres_invalidos()
    {
        var at = new DateTimeOffset(2026, 12, 6, 9, 32, 31, TimeSpan.Zero).ToLocalTime();
        var name = ResultLibrary.FileName(at, "Seedance 2.5: Mini", "Video", "runware-1.mp4");
        Assert.Equal($"{at:dd-MM-yyyy HH-mm-ss} Seedance 2.5 Mini Video runware-1.mp4", name);
        Assert.DoesNotContain("/", name);
        Assert.DoesNotContain(":", name);
    }

    [Fact]
    public void Add_move_o_arquivo_para_a_pasta_do_provedor_registra_e_remove()
    {
        var library = new ResultLibrary(() => _root);
        Directory.CreateDirectory(_root);
        var downloaded = Path.Combine(_root, "runware-1.mp4");
        File.WriteAllBytes(downloaded, [1, 2, 3]);

        var entry = library.Add(downloaded, "Video", DateTimeOffset.Now, "runware", "Runware", "m1", "Seedance 2.5", Guid.NewGuid(), "text-to-video", "e1");

        Assert.False(File.Exists(downloaded));
        var path = library.FullPath(entry);
        Assert.True(File.Exists(path));
        Assert.Equal("Runware", Path.GetFileName(Path.GetDirectoryName(path)));
        Assert.EndsWith("Seedance 2.5 Video runware-1.mp4", path);
        Assert.Equal("runware-1.mp4", Assert.Single(library.Entries()).ApiName);

        // outra instância lê o mesmo índice (a biblioteca vale para todos os projetos)
        Assert.Single(new ResultLibrary(() => _root).Entries());

        Assert.True(library.Remove(entry.Id));
        Assert.False(File.Exists(path));
        Assert.Empty(library.Entries());
    }

    [Fact]
    public void Entrada_cujo_arquivo_sumiu_nao_aparece_e_nomes_repetidos_ganham_numero()
    {
        var library = new ResultLibrary(() => _root);
        Directory.CreateDirectory(_root);
        var at = DateTimeOffset.Now;
        string Make()
        {
            var f = Path.Combine(_root, "a.mp4");
            File.WriteAllBytes(f, [1]);
            return library.FullPath(library.Add(f, "Video", at, "p", "Prov", "m", "Modelo", Guid.NewGuid(), "c", null));
        }
        var first = Make();
        var second = Make();
        Assert.NotEqual(first, second);
        Assert.Contains("(2)", second);
        File.Delete(first);
        Assert.Single(library.Entries());
    }
}
