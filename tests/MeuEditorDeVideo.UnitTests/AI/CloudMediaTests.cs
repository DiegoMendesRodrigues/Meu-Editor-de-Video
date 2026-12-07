// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.UnitTests.AI;

public sealed class CloudMediaTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "med-midia-ia-" + Guid.NewGuid().ToString("N"));

    public CloudMediaTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D, 0x49, 0x48, 0x44, 0x52];
    private static readonly byte[] Mp4 = [0, 0, 0, 0x20, (byte)'f', (byte)'t', (byte)'y', (byte)'p', (byte)'i', (byte)'s', (byte)'o', (byte)'m', 0, 0, 0, 0];

    private string Write(string name, byte[] bytes, string? folder = null)
    {
        var dir = folder ?? _root;
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, name);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    // ---------- validação do arquivo recebido ----------

    [Fact]
    public void Arquivo_valido_dentro_da_pasta_passa()
    {
        var path = Write("resultado.png", Png);
        var (full, kind) = GeneratedMediaValidator.Validate(new ProviderResult(path, "image/png", Png.Length), _root);
        Assert.Equal(Path.GetFullPath(path), full);
        Assert.Equal(MediaKind.Image, kind);
        Assert.Equal(MediaKind.Video, GeneratedMediaValidator.Validate(new ProviderResult(Write("v.mp4", Mp4), "video/mp4; codecs=avc1", 0), _root).Kind);
    }

    [Fact]
    public void Arquivo_fora_da_pasta_de_resultados_e_recusado()
    {
        var other = Path.Combine(Path.GetTempPath(), "med-fora-" + Guid.NewGuid().ToString("N"));
        try
        {
            var path = Write("fora.png", Png, other);
            var ex = Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(path, null, 0), _root));
            Assert.Contains("fora da pasta", ex.Message);
            // fuga por ".." também
            var traversal = Path.Combine(_root, "..", Path.GetFileName(other), "fora.png");
            Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(traversal, null, 0), _root));
        }
        finally { Directory.Delete(other, recursive: true); }
    }

    [Fact]
    public void Pasta_vizinha_com_o_mesmo_prefixo_nao_e_aceita()
    {
        var sibling = _root + "-irma";
        try
        {
            var path = Write("a.png", Png, sibling);
            Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(path, null, 0), _root));
        }
        finally { Directory.Delete(sibling, recursive: true); }
    }

    [Fact]
    public void Pasta_do_caminho_que_e_atalho_ou_juncao_e_recusada()
    {
        var outside = _root + "-fora";
        Directory.CreateDirectory(outside);
        File.WriteAllBytes(Path.Combine(outside, "a.png"), Png);
        Directory.CreateDirectory(_root);
        var link = Path.Combine(_root, "job");
        try
        {
            try
            {
                Directory.CreateSymbolicLink(link, outside);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
            {
                if (!OperatingSystem.IsWindows()) throw;
                // Windows sem privilégio de link simbólico: a junção não precisa dele.
                var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{outside}\"") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true };
                using var p = System.Diagnostics.Process.Start(psi)!;
                p.WaitForExit();
            }
            Assert.True(Directory.Exists(link), "não foi possível criar o atalho de pasta para o teste");

            var path = Path.Combine(link, "a.png"); // o caminho começa com a raiz, mas a pasta aponta para fora
            var ex2 = Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(path, null, 0), _root));
            Assert.Contains("atalho", ex2.Message);
        }
        finally
        {
            if (Directory.Exists(link)) Directory.Delete(link); // remove só o atalho, nunca o conteúdo de destino
            Directory.Delete(outside, recursive: true);
        }
    }

    [Theory]
    [InlineData("script.exe")]
    [InlineData("pagina.html")]
    [InlineData("semextensao")]
    public void Extensao_nao_permitida_e_recusada(string name)
    {
        var path = Write(name, Png);
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(path, null, 0), _root));
    }

    [Fact]
    public void Extensao_enganosa_e_recusada_pelos_bytes_iniciais()
    {
        var fake = Write("foto.png", "<html>nao sou imagem</html>"u8.ToArray());
        var ex = Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(fake, "image/png", 0), _root));
        Assert.Contains("não corresponde", ex.Message);
        var exeAsMp4 = Write("video.mp4", [0x4D, 0x5A, 0x90, 0, 3, 0, 0, 0, 4, 0, 0, 0, 0xFF, 0xFF, 0, 0]);
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(exeAsMp4, null, 0), _root));
    }

    [Fact]
    public void Tipo_declarado_incoerente_arquivo_vazio_e_download_parcial_sao_recusados()
    {
        var png = Write("a.png", Png);
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(png, "video/mp4", 0), _root));
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(Write("b.png", []), null, 0), _root));
        var partial = Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(png, "image/png", Png.Length + 1000), _root));
        Assert.Contains("incompleto", partial.Message);
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(Path.Combine(_root, "naoexiste.png"), null, 0), _root));
    }

    [Fact]
    public void Resultado_de_texto_valido_e_aceito_e_lido()
    {
        var path = Write("claude-msg_1.txt", new System.Text.UTF8Encoding(false).GetBytes("Bom dia, Helena.\n— Bom dia, Miguel."));
        var (full, kind) = GeneratedMediaValidator.ValidateAny(new ProviderResult(path, "text/plain; charset=utf-8", 0), _root);
        Assert.Equal(Path.GetFullPath(path), full);
        Assert.Equal(GeneratedMediaValidator.TextKind, kind);
        Assert.Contains("Miguel", GeneratedMediaValidator.ReadText(full));
        // mídia continua pelo mesmo caminho, com o nome do tipo
        Assert.Equal("Image", GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("a.png", Png), "image/png", 0), _root).Kind);
        // Validate (só mídia) segue recusando .txt
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.Validate(new ProviderResult(path, null, 0), _root));
    }

    [Fact]
    public void Resultado_de_texto_invalido_e_recusado()
    {
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("vazio.txt", []), null, 0), _root));
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("bin.txt", [0x4D, 0x5A, 0x90, 0x00, 0x03]), null, 0), _root));
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("latin1.txt", [0x6F, 0xE9, 0x6F]), null, 0), _root));
        Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("grande.txt", new byte[GeneratedMediaValidator.MaxTextBytes + 1]), null, 0), _root));
        var other = Path.Combine(Path.GetTempPath(), "med-fora-" + Guid.NewGuid().ToString("N"));
        try
        {
            Assert.Throws<GeneratedMediaRejectedException>(() => GeneratedMediaValidator.ValidateAny(new ProviderResult(Write("fora.txt", "ola"u8.ToArray(), other), null, 0), _root));
        }
        finally { Directory.Delete(other, true); }
    }

    // ---------- importação para a biblioteca ----------

    private sealed class FakeImport(bool succeed = true) : IMediaImportService
    {
        public AiOrigin? Origin;
        public string? Category;
        public Task<MediaImportResult> ImportAsync(IReadOnlyList<string> paths, string? category = null, IProgress<ImportProgress>? progress = null,
            CancellationToken cancellationToken = default, AiOrigin? origin = null)
        {
            Origin = origin;
            Category = category;
            if (!succeed) return Task.FromResult(new MediaImportResult([], [new ImportFailure(paths[0], "ilegível")], 0));
            var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Image, Name = Path.GetFileName(paths[0]), OriginalPath = paths[0], Origin = origin };
            return Task.FromResult(new MediaImportResult([asset], [], 0));
        }

        public Task<MediaImportResult> ImportSequenceAsync(string anyFrame, FrameRate? frameRate = null, string? category = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private static AiJobRecord Job() => new()
    {
        Id = Guid.NewGuid(), ProviderId = "prov-1", EndpointId = "ep-1", ModelId = "modelo-x", CapabilityId = "text-to-image",
        Status = AiJobStatus.Completed, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow,
    };

    [Fact]
    public async Task Importacao_grava_a_origem_sem_o_prompt_por_padrao()
    {
        var import = new FakeImport();
        var path = Write("r.png", Png);
        var job = Job();
        var asset = await new GeneratedMediaImporter(import).ImportAsync(job, new ProviderResult(path, "image/png", Png.Length), _root);
        Assert.Equal(GeneratedMediaImporter.Category, import.Category);
        Assert.Equal(("prov-1", "modelo-x", "ep-1", job.Id), (asset.Origin!.ProviderId, asset.Origin.ModelId, asset.Origin.EndpointId, asset.Origin.JobId));
        Assert.Null(asset.Origin.Prompt);
    }

    [Fact]
    public async Task Arquivo_invalido_nem_chega_a_ser_importado_e_falha_de_importacao_vira_mensagem()
    {
        var import = new FakeImport();
        var bad = Write("r.png", "nao-e-png"u8.ToArray());
        await Assert.ThrowsAsync<GeneratedMediaRejectedException>(() => new GeneratedMediaImporter(import).ImportAsync(Job(), new ProviderResult(bad, null, 0), _root));
        Assert.Null(import.Category);

        var good = Write("ok.png", Png);
        var ex = await Assert.ThrowsAsync<GeneratedMediaRejectedException>(() =>
            new GeneratedMediaImporter(new FakeImport(succeed: false)).ImportAsync(Job(), new ProviderResult(good, null, 0), _root));
        Assert.Contains("ilegível", ex.Message);
    }

    // ---------- inserção na linha do tempo ----------

    private static Project ProjectWith(MediaAsset asset)
    {
        var project = Project.CreateNew("Teste", new ProjectSettings { Width = 1280, Height = 720, FrameRate = FrameRate.Fps25 }, StorageMode.Linked, DateTimeOffset.UtcNow);
        return project with { Media = [asset] };
    }

    private static MediaAsset Generated(MediaKind kind, bool withOrigin = true) => new()
    {
        Id = Guid.NewGuid(), Kind = kind, Name = "gerado", OriginalPath = "x", Duration = MediaTime.FromSeconds(4), Width = 1280, Height = 720, FrameRate = FrameRate.Fps25,
        Origin = withOrigin ? new AiOrigin { ProviderId = "prov-1", ModelId = "m", JobId = Guid.NewGuid() } : null,
    };

    [Fact]
    public void Insercao_cria_o_clipe_no_cursor_e_nao_altera_o_projeto_original()
    {
        var asset = Generated(MediaKind.Video);
        var project = ProjectWith(asset);
        var sequence = project.MainSequence;
        var result = new PlaceGeneratedMediaCommand(sequence.Id, asset.Id, MediaTime.FromSeconds(2), MediaTime.FromSeconds(5)).Apply(project);

        var clip = Assert.Single(result.MainSequence.Tracks.SelectMany(t => t.Clips));
        Assert.Equal(asset.Id, clip.MediaAssetId);
        Assert.Equal(MediaTime.FromSeconds(2), clip.Start);
        Assert.Empty(project.MainSequence.Tracks.SelectMany(t => t.Clips)); // estados imutáveis: desfazer = voltar ao anterior
    }

    [Fact]
    public void Insercao_usa_trilha_livre_ou_cria_outra_quando_ocupada_e_nunca_usa_trilha_bloqueada()
    {
        var asset = Generated(MediaKind.Video);
        var project = ProjectWith(asset);
        var seq = project.MainSequence;
        var initial = project.MainSequence.Tracks.Count(t => t.Kind == TrackKind.Video);

        // mesmo intervalo repetido: cada clipe vai para uma trilha livre diferente; esgotadas as trilhas, cria uma nova
        var second = project;
        for (var n = 0; n < initial + 1; n++)
            second = new PlaceGeneratedMediaCommand(seq.Id, asset.Id, MediaTime.Zero, MediaTime.FromSeconds(5)).Apply(second);
        Assert.Equal(initial + 1, second.MainSequence.Tracks.Count(t => t.Kind == TrackKind.Video));
        Assert.All(second.MainSequence.Tracks.Where(t => t.Kind == TrackKind.Video), t => Assert.Single(t.Clips));

        // todas as trilhas de vídeo bloqueadas → também cria uma nova (não escreve em trilha bloqueada)
        var locked = second.WithSequence(second.MainSequence with { Tracks = [.. second.MainSequence.Tracks.Select(t => t.Kind == TrackKind.Video ? t with { IsLocked = true } : t)] });
        var third = new PlaceGeneratedMediaCommand(seq.Id, asset.Id, MediaTime.Zero, MediaTime.FromSeconds(5)).Apply(locked);
        Assert.All(third.MainSequence.Tracks.Where(t => t.IsLocked), t => Assert.Equal(locked.MainSequence.Tracks.First(x => x.Id == t.Id).Clips.Count, t.Clips.Count));
    }

    [Fact]
    public void Trilha_escolhida_e_bloqueada_rejeita_a_edicao()
    {
        var asset = Generated(MediaKind.Video);
        var project = ProjectWith(asset);
        var video = project.MainSequence.Tracks.First(t => t.Kind == TrackKind.Video);
        var locked = project.WithSequence(project.MainSequence with { Tracks = [.. project.MainSequence.Tracks.Select(t => t.Id == video.Id ? t with { IsLocked = true } : t)] });
        var ex = Assert.Throws<EditRejectedException>(() => new PlaceGeneratedMediaCommand(project.MainSequence.Id, asset.Id, MediaTime.Zero, MediaTime.FromSeconds(5), VideoTrackId: video.Id).Apply(locked));
        Assert.Contains("bloqueada", ex.Message);
    }

    [Fact]
    public void Midia_que_nao_veio_da_IA_na_nuvem_ou_inexistente_e_rejeitada()
    {
        var plain = Generated(MediaKind.Video, withOrigin: false);
        var project = ProjectWith(plain);
        Assert.Throws<EditRejectedException>(() => new PlaceGeneratedMediaCommand(project.MainSequence.Id, plain.Id, MediaTime.Zero, MediaTime.FromSeconds(5)).Apply(project));
        Assert.Throws<EditRejectedException>(() => new PlaceGeneratedMediaCommand(project.MainSequence.Id, Guid.NewGuid(), MediaTime.Zero, MediaTime.FromSeconds(5)).Apply(project));
    }

    [Fact]
    public void Imagem_gerada_usa_a_duracao_pedida()
    {
        var asset = Generated(MediaKind.Image) with { Duration = MediaTime.Zero };
        var project = ProjectWith(asset);
        var result = new PlaceGeneratedMediaCommand(project.MainSequence.Id, asset.Id, MediaTime.Zero, MediaTime.FromSeconds(3)).Apply(project);
        Assert.Equal(MediaTime.FromSeconds(3), result.MainSequence.Tracks.SelectMany(t => t.Clips).Single().Duration);
    }
}
