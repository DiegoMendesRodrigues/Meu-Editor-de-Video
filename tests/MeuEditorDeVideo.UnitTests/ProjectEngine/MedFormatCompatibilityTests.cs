// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using System.IO;
using System.IO.Compression;
using MeuEditorDeVideo.Core.Projects;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Infrastructure.Paths;
using MeuEditorDeVideo.ProjectEngine;
using MeuEditorDeVideo.ProjectEngine.Format;
using Microsoft.Extensions.Logging.Abstractions;

namespace MeuEditorDeVideo.UnitTests.ProjectEngine;

/// <summary>
/// Compatibilidade do formato .med: um arquivo gravado pela versão 1.4 e guardado no repositório
/// (<c>Fixtures/med/v1.4.med</c>) precisa abrir com os mesmos dados. Se um nome de campo do JSON mudar, este teste
/// quebra. Ao criar um novo formato, mantenha o arquivo antigo, grave o novo (MED_GERAR_FIXTURES=1 regrava o da versão
/// atual) e acrescente-o à lista. As versões 1.0 a 1.3 são simuladas: as migrações até a 1.4 não alteram o JSON, então o
/// arquivo é o mesmo com o manifesto datado de uma versão anterior (arquivos reais dessas versões não foram guardados).
/// </summary>
public sealed class MedFormatCompatibilityTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "med-compat-" + Guid.NewGuid().ToString("N"));

    private static string FixtureFolder
    {
        get
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln")))
                    return Path.Combine(dir.FullName, "tests", "MeuEditorDeVideo.UnitTests", "Fixtures", "med");
            throw new InvalidOperationException("Raiz do repositório não encontrada.");
        }
    }

    private MedProjectStore NewStore()
    {
        var paths = new AppPaths(Path.Combine(_root, "roaming"), Path.Combine(_root, "local"));
        paths.EnsureCreated();
        return new MedProjectStore(paths, NullLogger<MedProjectStore>.Instance);
    }

    private static Project BuildReferenceProject()
    {
        var asset = new MediaAsset
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Kind = MediaKind.Video,
            Name = "praia.mp4",
            OriginalPath = @"C:\videos\praia.mp4",
            FileSize = 2048,
            LastWriteUtc = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            Fingerprint = "fingerprint-de-referencia",
            Duration = MediaTime.FromSeconds(3),
            Width = 1280,
            Height = 720,
            FrameRate = FrameRate.Fps25,
        };
        var project = Project.CreateNew("Projeto de referência", new ProjectSettings { Width = 1280, Height = 720, FrameRate = FrameRate.Fps25 },
            StorageMode.Linked, new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.Zero)) with { Media = [asset] };
        var parameter = EffectCatalog.Find(EffectCatalog.ColorAdjust)!.Parameters[0].Key;
        var clip = new Clip
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            MediaAssetId = asset.Id,
            Start = MediaTime.Zero,
            Duration = MediaTime.FromSeconds(2),
            SourceIn = MediaTime.FromSeconds(1),
            Speed = new Rational(1, 2),
            Opacity = 0.5,
            Transform = new Transform { X = 12.5, ScaleX = 1.5, CropLeft = 3 },
            LabelColor = "#C0474F",
            Effects =
            [
                new EffectInstance
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Type = EffectCatalog.ColorAdjust,
                    Parameters = ImmutableDictionary<string, double>.Empty.Add(parameter, 17),
                },
            ],
        };
        var sequence = project.MainSequence;
        var tracks = sequence.Tracks
            .SetItem(0, sequence.Tracks[0] with { Clips = [clip] })
            .SetItem(1, sequence.Tracks[1] with { IsLocked = true });
        var marker = new Marker { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Time = FrameRate.Fps25.FrameToTime(50), Name = "Corte" };
        return project.WithSequence(sequence with { Tracks = tracks, Markers = [marker] });
    }

    [Fact]
    public async Task Gerar_o_arquivo_da_versao_atual_quando_pedido()
    {
        if (Environment.GetEnvironmentVariable("MED_GERAR_FIXTURES") != "1") return;
        Directory.CreateDirectory(FixtureFolder);
        var target = Path.Combine(FixtureFolder, $"v{MedMigrator.Current}.med");
        if (File.Exists(target)) File.Delete(target);
        await NewStore().SaveAsync(new SaveRequest(BuildReferenceProject(), target, IncludeMedia: false, new Dictionary<Guid, string>()));
    }

    private static void AssertReference(Project project)
    {
        Assert.Equal("Projeto de referência", project.Name);
        Assert.Equal(StorageMode.Linked, project.StorageMode);
        Assert.Equal(1280, project.Settings.Width);
        var media = Assert.Single(project.Media);
        Assert.Equal("praia.mp4", media.Name);
        Assert.Equal("fingerprint-de-referencia", media.Fingerprint);
        Assert.Equal(MediaTime.FromSeconds(3), media.Duration);

        var sequence = project.MainSequence;
        Assert.True(sequence.Tracks[1].IsLocked);
        var clip = Assert.Single(sequence.Tracks[0].Clips);
        Assert.Equal(new Rational(1, 2), clip.Speed);
        Assert.Equal(0.5, clip.Opacity);
        Assert.Equal(12.5, clip.Transform.X);
        Assert.Equal(1.5, clip.Transform.ScaleX);
        Assert.Equal(MediaTime.FromSeconds(1), clip.SourceIn);
        Assert.Equal("#C0474F", clip.LabelColor);
        var effect = Assert.Single(clip.Effects);
        Assert.Equal(EffectCatalog.ColorAdjust, effect.Type);
        Assert.Equal(17, Assert.Single(effect.Parameters).Value);
        Assert.Equal("Corte", Assert.Single(sequence.Markers).Name);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_4_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.4.med"));

        Assert.Equal("1.4", loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated); // 1.4 → 1.5 (origem da mídia gerada pela IA): campo novo, ausente = mídia do usuário
        AssertReference(loaded.Project);
        Assert.Null(loaded.Project.Media[0].Origin);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_5_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.5.med"));

        Assert.Equal("1.5", loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated); // 1.5 → 1.6 → 1.7 (keyframes de efeito e Time Warp suave: campos novos, ausentes = neutros)
        AssertReference(loaded.Project);
        Assert.True(Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips).Effects[0].Keyframes.IsEmpty);
        Assert.False(loaded.Project.MainSequence.Tracks[0].Clips[0].SpeedRampSmooth);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_6_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.6.med"));

        Assert.Equal("1.6", loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated); // 1.6 → 1.7 (Time Warp suave)
        AssertReference(loaded.Project);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_7_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.7.med"));

        Assert.Equal("1.7", loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated); // 1.7 → 1.8 (âncora ao rosto)
        AssertReference(loaded.Project);
        Assert.Null(Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips).FaceLink);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_8_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.8.med"));

        Assert.Equal("1.8", loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated); // 1.8 → 1.9 (pedaço de curva de velocidade)
        AssertReference(loaded.Project);
        var clip = Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips);
        Assert.Null(clip.FaceLink);
        Assert.Null(clip.SpeedRampSlice);
    }

    [Fact]
    public async Task Arquivo_gravado_pela_versao_1_9_abre_com_os_mesmos_dados()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.9.med"));

        Assert.Equal("1.9", loaded.FormatVersionOnDisk);
        Assert.False(loaded.WasMigrated);
        AssertReference(loaded.Project);
    }

    [Fact]
    public async Task Arquivo_1_6_abre_sem_ancora_ao_rosto()
    {
        var loaded = await NewStore().LoadAsync(Path.Combine(FixtureFolder, "v1.6.med"));

        Assert.True(loaded.WasMigrated); // 1.6 → 1.7 (âncora ao rosto): campos novos, ausentes = sem âncora
        var clip = Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips);
        Assert.Null(clip.FaceLink);
        Assert.Null(clip.FaceTrack);
    }

    [Fact]
    public async Task Ancora_ao_rosto_sobrevive_a_gravar_e_abrir_o_arquivo()
    {
        var reference = BuildReferenceProject();
        var clip = reference.MainSequence.Tracks[0].Clips[0];
        var link = new FaceLink { ClipId = Guid.NewGuid(), Point = FaceAnchorPoint.Mouth, OffsetY = 12, Smoothing = 0.3, ReferenceTime = MediaTime.FromSeconds(1) };
        var track = new FaceTrack { Samples = [FaceAnchorMath.Found(MediaTime.Zero, 0.1, 3, Enum.GetValues<FaceAnchorPoint>().Select(_ => (0.5, 0.5)))] };
        var anchored = reference.WithSequence(reference.MainSequence with
        {
            Tracks = reference.MainSequence.Tracks.SetItem(0, reference.MainSequence.Tracks[0] with { Clips = [clip with { FaceLink = link, FaceTrack = track }] }),
        });
        Directory.CreateDirectory(_root);
        var target = Path.Combine(_root, "ancora-ao-rosto.med");
        await NewStore().SaveAsync(new SaveRequest(anchored, target, IncludeMedia: false, new Dictionary<Guid, string>()));

        var loaded = await NewStore().LoadAsync(target);
        var back = Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips);
        Assert.Equal(link, back.FaceLink);
        Assert.Equal(track.Samples[0].Points, back.FaceTrack!.Samples[0].Points);
    }

    [Fact]
    public async Task Pedaco_de_curva_de_velocidade_sobrevive_a_gravar_e_abrir()
    {
        var reference = BuildReferenceProject();
        var clip = reference.MainSequence.Tracks[0].Clips[0] with
        {
            SpeedRamp = [new SpeedPoint(0, 0.5), new SpeedPoint(0.4, 3), new SpeedPoint(1, 1)],
            SpeedRampSmooth = true,
            SpeedRampSlice = new SpeedRampSlice(MediaTime.FromSeconds(1), MediaTime.FromSeconds(1), MediaTime.FromSeconds(4), MediaTime.FromSeconds(1) + new MediaTime(7)),
        };
        var project = reference.WithSequence(reference.MainSequence with
        {
            Tracks = reference.MainSequence.Tracks.SetItem(0, reference.MainSequence.Tracks[0] with { Clips = [clip] }),
        });
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "warp.med");
        var store = NewStore();
        await store.SaveAsync(new SaveRequest(project, path, IncludeMedia: false, new Dictionary<Guid, string>()));
        var loaded = (await store.LoadAsync(path)).Project.MainSequence.Tracks[0].Clips[0];
        Assert.Equal(clip.SpeedRampSlice, loaded.SpeedRampSlice);
        Assert.Equal(clip.SpeedRamp, loaded.SpeedRamp);
    }

    [Fact]
    public async Task Keyframes_de_efeito_sobrevivem_a_gravar_e_abrir()
    {
        var reference = BuildReferenceProject();
        var clip = reference.MainSequence.Tracks[0].Clips[0];
        var effect = clip.Effects[0] with
        {
            Keyframes = System.Collections.Immutable.ImmutableDictionary<string, System.Collections.Immutable.ImmutableList<Keyframe>>.Empty
                .Add("brightness", [new Keyframe(MediaTime.Zero, 10, Easing.Linear), new Keyframe(MediaTime.FromSeconds(1), 60, Easing.Hold)]),
        };
        var animated = reference.WithSequence(reference.MainSequence with
        {
            Tracks = reference.MainSequence.Tracks.SetItem(0, reference.MainSequence.Tracks[0] with { Clips = [clip with { Effects = [effect] }] }),
        });
        Directory.CreateDirectory(_root);
        var target = Path.Combine(_root, "keyframes-de-efeito.med");
        var store = NewStore();
        await store.SaveAsync(new SaveRequest(animated, target, IncludeMedia: false, new Dictionary<Guid, string>()));

        var loaded = await store.LoadAsync(target);

        var keys = Assert.Single(loaded.Project.MainSequence.Tracks[0].Clips[0].Effects[0].Keyframes);
        Assert.Equal("brightness", keys.Key);
        Assert.Equal([new Keyframe(MediaTime.Zero, 10, Easing.Linear), new Keyframe(MediaTime.FromSeconds(1), 60, Easing.Hold)], keys.Value);
    }

    [Fact]
    public async Task Time_Warp_e_inversao_do_clipe_sobrevivem_ao_salvar_e_abrir()
    {
        var reference = BuildReferenceProject();
        var seq = reference.MainSequence;
        var clip = seq.Tracks[0].Clips[0] with
        {
            Reverse = true,
            SpeedRamp = SpeedRamps.Presets.First(p => p.Name == "Pulso").Points,
            SpeedRampSmooth = true,
        };
        var project = reference.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) });
        Directory.CreateDirectory(_root);
        var target = Path.Combine(_root, "warp.med");
        var store = NewStore();
        await store.SaveAsync(new SaveRequest(project, target, IncludeMedia: false, new Dictionary<Guid, string>()));

        var loaded = (await store.LoadAsync(target)).Project.MainSequence.Tracks[0].Clips[0];

        Assert.True(loaded.Reverse);
        Assert.True(loaded.SpeedRampSmooth);
        Assert.Equal(clip.SpeedRamp, loaded.SpeedRamp);
    }

    [Fact]
    public async Task Origem_da_midia_gerada_pela_IA_e_gravada_e_lida_sem_o_prompt_por_padrao()
    {
        var job = Guid.NewGuid();
        var reference = BuildReferenceProject();
        var withOrigin = reference with
        {
            Media = [reference.Media[0] with { Origin = new AiOrigin { ProviderId = "prov-1", ModelId = "modelo-x", EndpointId = "ep-1", JobId = job, CreatedAt = new DateTimeOffset(2026, 12, 5, 1, 2, 3, TimeSpan.Zero) } }],
        };
        Directory.CreateDirectory(_root);
        var target = Path.Combine(_root, "origem.med");
        var store = NewStore();
        await store.SaveAsync(new SaveRequest(withOrigin, target, IncludeMedia: false, new Dictionary<Guid, string>()));

        var loaded = await store.LoadAsync(target);
        var origin = loaded.Project.Media[0].Origin!;
        Assert.Equal(("prov-1", "modelo-x", "ep-1", job), (origin.ProviderId, origin.ModelId, origin.EndpointId, origin.JobId));
        Assert.Null(origin.Prompt);
        using var zip = ZipFile.OpenRead(target);
        using var reader = new StreamReader(zip.GetEntry(MedLayout.Project)!.Open());
        Assert.DoesNotContain("\"prompt\":\"", reader.ReadToEnd().Replace(" ", ""), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Efeito_de_acessorio_no_rosto_e_gravado_e_lido_com_os_parametros()
    {
        var reference = BuildReferenceProject();
        var accessory = EffectCatalog.WithValue(EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.Accessory), "accessory", 7), "scale", 130);
        var track = reference.MainSequence.Tracks[0];
        var project = reference.WithSequence(reference.MainSequence with
        {
            Tracks = reference.MainSequence.Tracks.SetItem(0, track with { Clips = [track.Clips[0] with { Effects = track.Clips[0].Effects.Add(accessory) }] }),
        });
        Directory.CreateDirectory(_root);
        var target = Path.Combine(_root, "acessorio.med");
        var store = NewStore();
        await store.SaveAsync(new SaveRequest(project, target, IncludeMedia: false, new Dictionary<Guid, string>()));

        var loaded = (await store.LoadAsync(target)).Project.MainSequence.Tracks[0].Clips[0].Effects.Single(e => e.Type == EffectCatalog.Accessory);
        Assert.Equal(7, EffectCatalog.Value(loaded, "accessory"));
        Assert.Equal(130, EffectCatalog.Value(loaded, "scale"));
        Assert.Equal(100, EffectCatalog.Value(loaded, "opacity")); // ausente no arquivo = padrão do catálogo
    }

    [Theory]
    [InlineData("1.0")]
    [InlineData("1.1")]
    [InlineData("1.2")]
    [InlineData("1.3")]
    public async Task Versoes_anteriores_sao_migradas_e_abrem_com_os_mesmos_dados(string version)
    {
        Directory.CreateDirectory(_root);
        var copy = Path.Combine(_root, $"v{version}.med");
        File.Copy(Path.Combine(FixtureFolder, "v1.4.med"), copy);
        using (var zip = ZipFile.Open(copy, ZipArchiveMode.Update))
        {
            var entry = zip.GetEntry(MedLayout.Manifest)!;
            string text;
            using (var reader = new StreamReader(entry.Open())) text = reader.ReadToEnd();
            var updated = System.Text.RegularExpressions.Regex.Replace(text, "\"formatVersion\"\\s*:\\s*\"1\\.4\"", $"\"formatVersion\": \"{version}\"");
            Assert.NotEqual(text, updated);
            entry.Delete();
            using var writer = new StreamWriter(zip.CreateEntry(MedLayout.Manifest).Open());
            writer.Write(updated);
        }

        var loaded = await NewStore().LoadAsync(copy);

        Assert.Equal(version, loaded.FormatVersionOnDisk);
        Assert.True(loaded.WasMigrated);
        AssertReference(loaded.Project);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
}
