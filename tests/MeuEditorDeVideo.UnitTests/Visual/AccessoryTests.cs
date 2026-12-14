// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using System.Text.Json;
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Media;

namespace MeuEditorDeVideo.UnitTests.Visual;

/// <summary>Efeito "Acessórios no rosto" (ai.accessory): catálogo, geometria das âncoras, suavização e desenho.</summary>
public sealed class AccessoryTests
{
    private static string Repo
    {
        get
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) return dir.FullName;
            throw new InvalidOperationException("Raiz do repositório não encontrada.");
        }
    }

    /// <summary>
    /// Rosto sintético de 478 pontos, de frente: olhos em y=100 (cantos externos 80 e 120), testa em y=50, queixo em y=150,
    /// rosto de 80 px de largura. Girado em <paramref name="rollDegrees"/> em torno de (100, 100).
    /// </summary>
    private static FaceLandmarks Face(double rollDegrees = 0, double dx = 0, double dy = 0)
    {
        var xs = new float[478];
        var ys = new float[478];
        for (var i = 0; i < 478; i++) (xs[i], ys[i]) = (100, 100);
        void Set(int i, double x, double y) => (xs[i], ys[i]) = ((float)x, (float)y);
        Set(33, 80, 100); Set(133, 90, 100); Set(263, 120, 100); Set(362, 110, 100);
        Set(234, 60, 100); Set(454, 140, 100); Set(10, 100, 50); Set(152, 100, 150); Set(9, 100, 80);
        Set(2, 100, 118); Set(0, 100, 128); Set(61, 88, 135); Set(291, 112, 135);
        Set(13, 100, 134); Set(14, 100, 138); Set(1, 100, 112); Set(98, 94, 118); Set(327, 106, 118);
        var rad = rollDegrees * Math.PI / 180;
        double cos = Math.Cos(rad), sin = Math.Sin(rad);
        for (var i = 0; i < 478; i++)
        {
            double x = xs[i] - 100, y = ys[i] - 100;
            xs[i] = (float)(100 + dx + x * cos - y * sin);
            ys[i] = (float)(100 + dy + x * sin + y * cos);
        }
        return new FaceLandmarks(xs, ys);
    }

    private static AccessoryDefinition Def(string id) => AccessoryCatalog.Find(id)!;

    // ---------------------------------------------------------------- catálogo e arquivos

    [Fact]
    public void Catalogo_tem_ao_menos_quatorze_acessorios_com_ids_unicos_e_ordem_travada()
    {
        Assert.True(AccessoryCatalog.All.Count >= 14);
        Assert.Equal(AccessoryCatalog.All.Count, AccessoryCatalog.All.Select(a => a.Id).Distinct().Count());
        var travados = File.ReadAllLines(Path.Combine(Repo, "tests", "MeuEditorDeVideo.UnitTests", "Domain", "acessorios-persistidos.txt"))
            .Where(l => l.Length > 0).ToList();
        // O valor gravado no .med é o índice: a lista travada tem de ser prefixo da atual (só se acrescenta ao final).
        Assert.Equal(travados, AccessoryCatalog.All.Take(travados.Count).Select(a => a.Id).ToList());
    }

    [Fact]
    public void Cada_acessorio_tem_svg_embutido_indice_e_credito()
    {
        var indice = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repo, "resources", "accessories", "indice.json"))).RootElement;
        var doIndice = indice.GetProperty("acessorios").EnumerateArray().ToList();
        Assert.Equal(AccessoryCatalog.All.Select(a => a.Id), doIndice.Select(a => a.GetProperty("id").GetString()));
        var creditos = File.ReadAllText(Path.Combine(Repo, "resources", "accessories", "CREDITOS_ACESSORIOS.md"));
        for (var i = 0; i < AccessoryCatalog.All.Count; i++)
        {
            var def = AccessoryCatalog.All[i];
            Assert.Equal(def.Name, doIndice[i].GetProperty("nome").GetString());
            Assert.Equal(def.Anchor.ToString(), doIndice[i].GetProperty("ancora").GetString());
            Assert.Contains($"| {def.Id} |", creditos);
            var svg = AccessorySvgs.Source(def.Id);
            Assert.NotNull(svg);
            Assert.Contains(AccessoryCatalog.Credit, svg);
            Assert.Equal(svg, File.ReadAllText(Path.Combine(Repo, "resources", "accessories", def.Id + ".svg")));
            var raster = AccessorySvgs.Get(def.Id, 200);
            Assert.NotNull(raster);
            Assert.Equal(AccessorySvgs.Bucket(200), raster!.Width);
            Assert.Same(raster, AccessorySvgs.Get(def.Id, 193)); // mesma faixa de largura: cache
            Assert.NotNull(AccessoryGallery.Choices[i].Thumbnail);
        }
    }

    [Fact]
    public void Cada_acessorio_desenha_pixels_visiveis()
    {
        foreach (var def in AccessoryCatalog.All)
        {
            var raster = AccessorySvgs.Get(def.Id, 256)!;
            var visible = 0;
            var span = raster.Bitmap.GetPixelSpan();
            for (var i = 3; i < span.Length; i += 4) if (span[i] > 32) visible++;
            Assert.True(visible > raster.Width * raster.Height / 40, $"{def.Id}: desenho quase vazio");
        }
    }

    [Fact]
    public void Efeito_do_catalogo_tem_padroes_neutros_e_opacidade_zero_e_neutra()
    {
        var e = EffectCatalog.Create(EffectCatalog.Accessory);
        Assert.Equal(EffectCategory.Ai, EffectCatalog.Find(EffectCatalog.Accessory)!.Category);
        Assert.Equal(0, EffectCatalog.Value(e, "accessory"));
        Assert.Equal(100, EffectCatalog.Value(e, "scale"));
        Assert.Equal(0, EffectCatalog.Value(e, "offsetX"));
        Assert.Equal(0, EffectCatalog.Value(e, "offsetY"));
        Assert.Equal(0, EffectCatalog.Value(e, "rotation"));
        Assert.Equal(100, EffectCatalog.Value(e, "opacity"));
        Assert.Equal(0, EffectCatalog.Value(e, "follow")); // "Sim"
        Assert.False(EffectCatalog.IsNeutral(e));
        Assert.True(EffectCatalog.IsNeutral(EffectCatalog.WithValue(e, "opacity", 0)));
        Assert.Equal(AccessoryCatalog.All.Count, EffectCatalog.Find(EffectCatalog.Accessory)!.Parameters.First(p => p.Key == "accessory").Options!.Count);
    }

    // ---------------------------------------------------------------- geometria

    [Fact]
    public void Oculos_ficam_no_centro_dos_olhos_com_largura_pelos_cantos_externos()
    {
        var def = Def("oculos-redondos");
        var p = AccessoryAnchors.Compute(Face(), def, 1, 0, 0, 0, true)!.Value;
        Assert.Equal(100, p.X, 3);
        Assert.Equal(100, p.Y, 3);
        Assert.Equal(40 * def.WidthFactor, p.Width, 3);
        Assert.Equal(0, p.RotationDegrees, 3);
    }

    [Fact]
    public void Rotacao_segue_a_linha_dos_olhos_e_a_escala_nao_muda_com_o_giro()
    {
        var def = Def("oculos-redondos");
        var reta = AccessoryAnchors.Compute(Face(), def, 1, 0, 0, 0, true)!.Value;
        var girada = AccessoryAnchors.Compute(Face(30), def, 1, 0, 0, 0, true)!.Value;
        Assert.Equal(30, girada.RotationDegrees, 3);
        Assert.Equal(reta.Width, girada.Width, 3);
        Assert.Equal(100, girada.X, 3);
        // Sem seguir a inclinação: fica na vertical da imagem, só vale o giro extra.
        var fixa = AccessoryAnchors.Compute(Face(30), def, 1, 0, 0, 10, false)!.Value;
        Assert.Equal(10, fixa.RotationDegrees, 3);
    }

    [Fact]
    public void Chapeu_senta_no_topo_da_testa_acima_dos_olhos_e_com_a_largura_do_rosto()
    {
        var def = Def("cartola");
        var p = AccessoryAnchors.Compute(Face(), def, 1, 0, 0, 0, true)!.Value;
        Assert.Equal(100, p.X, 3);
        Assert.InRange(p.Y, 50, 70); // topo da testa (y = 50), um pouco para dentro
        Assert.True(p.Y < 100, "o chapéu deve ficar acima dos olhos");
        Assert.Equal(80 * def.WidthFactor, p.Width, 3);
    }

    [Theory]
    [InlineData("bigode", 118, 128)]
    [InlineData("barba", 134, 138)]
    [InlineData("nariz-de-palhaco", 112, 112)]
    [InlineData("bandana", 65, 80)]
    [InlineData("mascara-de-heroi", 100, 100)]
    public void Ancoras_ficam_nas_regioes_esperadas_do_rosto(string id, double yMin, double yMax)
    {
        var p = AccessoryAnchors.Compute(Face(), Def(id), 1, 0, 0, 0, true)!.Value;
        Assert.Equal(100, p.X, 3);
        Assert.InRange(p.Y, yMin - 0.001, yMax + 0.001);
    }

    [Fact]
    public void Escala_e_deslocamentos_seguem_os_eixos_do_rosto()
    {
        var def = Def("oculos-redondos");
        var basico = AccessoryAnchors.Compute(Face(), def, 1, 0, 0, 0, true)!.Value;
        var maior = AccessoryAnchors.Compute(Face(), def, 1.5, 0, 0, 0, true)!.Value;
        Assert.Equal(basico.Width * 1.5, maior.Width, 3);
        var abaixo = AccessoryAnchors.Compute(Face(), def, 1, 0, 0.5, 0, true)!.Value;
        Assert.Equal(100 + basico.Width * 0.5, abaixo.Y, 3);
        // Com a cabeça girada 90°, "para baixo no rosto" aponta para a esquerda da imagem.
        var lado = AccessoryAnchors.Compute(Face(90), def, 1, 0, 0.5, 0, true)!.Value;
        Assert.Equal(100 - basico.Width * 0.5, lado.X, 2);
        Assert.Equal(100, lado.Y, 2);
    }

    [Fact]
    public void Segue_o_rosto_quando_ele_se_move()
    {
        var def = Def("oculos-redondos");
        var a = AccessoryAnchors.Compute(Face(), def, 1, 0, 0, 0, true)!.Value;
        var b = AccessoryAnchors.Compute(Face(0, 25, -10), def, 1, 0, 0, 0, true)!.Value;
        Assert.Equal(a.X + 25, b.X, 3);
        Assert.Equal(a.Y - 10, b.Y, 3);
    }

    [Fact]
    public void Sem_rosto_ou_com_pontos_de_menos_nada_e_calculado()
    {
        Assert.Null(AccessoryAnchors.Compute(null, Def("bigode"), 1, 0, 0, 0, true));
        Assert.Null(AccessoryAnchors.Compute(new FaceLandmarks(new float[100], new float[100]), Def("bigode"), 1, 0, 0, 0, true));
        // Rosto degenerado (todos os pontos no mesmo lugar).
        Assert.Null(AccessoryAnchors.Compute(new FaceLandmarks(new float[478], new float[478]), Def("coroa"), 1, 0, 0, 0, true));
    }

    // ---------------------------------------------------------------- suavização

    [Fact]
    public void Suavizacao_reduz_o_tremor_segue_movimento_largo_e_reinicia_nos_saltos()
    {
        var smoother = new AccessorySmoother();
        Guid fx = Guid.NewGuid(), asset = Guid.NewGuid();
        var pose = new AccessoryPose(100, 100, 40, 0, 100);
        Assert.Equal(pose, smoother.Smooth(fx, asset, 0, pose));

        // Tremor de 1 px: a saída se mexe bem menos que a entrada.
        var jitter = pose with { X = 101 };
        var s1 = smoother.Smooth(fx, asset, 1 / 30.0, jitter);
        Assert.InRange(s1.X, 100.2, 100.6);

        // Mesmo quadro de novo (repintura): devolve a pose já suavizada, sem acumular.
        Assert.Equal(s1, smoother.Smooth(fx, asset, 1 / 30.0, pose with { X = 150 }));

        // Movimento largo (metade do tamanho): segue quase sem atraso.
        var far = smoother.Smooth(fx, asset, 2 / 30.0, pose with { X = 130 });
        Assert.InRange(far.X, 125, 130);

        // Salto no tempo (corte ou volta): usa a pose nova direto.
        Assert.Equal(pose with { X = 10 }, smoother.Smooth(fx, asset, 5, pose with { X = 10 }));
        Assert.Equal(pose with { X = 20 }, smoother.Smooth(fx, asset, 1, pose with { X = 20 }));
    }

    [Fact]
    public void Suavizacao_do_giro_atravessa_o_limite_de_180_graus_pelo_lado_curto()
    {
        var a = new AccessoryPose(0, 0, 40, 175, 100);
        var b = new AccessoryPose(0, 0, 40, -175, 100);
        var r = AccessorySmoother.Blend(a, b).RollDegrees;
        Assert.True(Math.Abs(r) > 170, $"giro {r}: deveria passar perto de ±180, não por 0");
    }

    // ---------------------------------------------------------------- desenho

    private static BgraImage Flat(int w, int h, byte value = 120)
    {
        var px = new byte[w * h * 4];
        for (var i = 0; i < px.Length; i += 4) (px[i], px[i + 1], px[i + 2], px[i + 3]) = (value, value, value, 255);
        return new BgraImage(w, h, px);
    }

    private static bool SameAt(BgraImage a, BgraImage b, int x, int y) =>
        a.Pixels.AsSpan((y * a.Width + x) * 4, 4).SequenceEqual(b.Pixels.AsSpan((y * b.Width + x) * 4, 4));

    [Fact]
    public void Desenho_com_rosto_sintetico_altera_so_a_regiao_do_acessorio()
    {
        var image = Flat(200, 200);
        var e = EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.Accessory), "accessory", 0);
        var result = new AccessoryRenderer().Apply(image, Face(), e, Guid.NewGuid(), 0);

        var placement = AccessoryAnchors.Compute(Face(), Def("oculos-redondos"), 1, 0, 0, 0, true)!.Value;
        var half = placement.Width / 2 + 3;
        var changed = 0;
        for (var y = 0; y < 200; y++)
            for (var x = 0; x < 200; x++)
            {
                var same = SameAt(image, result, x, y);
                if (Math.Abs(x - placement.X) > half || Math.Abs(y - placement.Y) > half) Assert.True(same, $"pixel fora da região alterado: {x},{y}");
                else if (!same) changed++;
            }
        Assert.True(changed > 300, $"poucos pixels alterados: {changed}");
        Assert.Equal(255, result.Pixels[(100 * 200 + 20) * 4 + 3]);
    }

    [Fact]
    public void Opacidade_zero_nada_muda_e_meia_opacidade_mistura()
    {
        var image = Flat(200, 200);
        var cheio = EffectCatalog.Create(EffectCatalog.Accessory);
        var zero = EffectCatalog.WithValue(cheio, "opacity", 0);
        Assert.Same(image, new AccessoryRenderer().Apply(image, Face(), zero, Guid.NewGuid(), 0));

        var a = new AccessoryRenderer().Apply(image, Face(), cheio, Guid.NewGuid(), 0);
        var b = new AccessoryRenderer().Apply(image, Face(), EffectCatalog.WithValue(cheio, "opacity", 40), Guid.NewGuid(), 0);
        long Diff(BgraImage r) { long d = 0; for (var i = 0; i < r.Pixels.Length; i++) d += Math.Abs(r.Pixels[i] - image.Pixels[i]); return d; }
        Assert.InRange(Diff(b), 1, Diff(a) - 1);
    }

    [Fact]
    public void Acessorio_fora_do_quadro_nao_causa_erro()
    {
        var image = Flat(40, 40);
        var e = EffectCatalog.Create(EffectCatalog.Accessory);
        // Rosto muito à direita e embaixo, fora do quadro de 40×40.
        var result = new AccessoryRenderer().Apply(image, Face(0, 500, 500), e, Guid.NewGuid(), 0);
        Assert.Same(image, result);
    }

    [Fact]
    public void Processador_nao_desenha_sem_rosto_e_desenha_com_rosto()
    {
        var image = Flat(200, 200);
        var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Image, Name = "x", OriginalPath = "x.png" };
        var e = EffectCatalog.Create(EffectCatalog.Accessory);

        var semRosto = new AiFrameProcessor(new NoSegmentation(), new Faces(null));
        var (a, alphaA) = semRosto.Apply(e, image, asset, null, default, (_, _) => null, 1);
        Assert.Same(image, a);
        Assert.False(alphaA);

        var comRosto = new AiFrameProcessor(new NoSegmentation(), new Faces(Face()));
        var (b, _) = comRosto.Apply(e, image, asset, null, MediaTime.Zero, (_, _) => null, 1);
        Assert.NotSame(image, b);
        Assert.False(b.Pixels.AsSpan().SequenceEqual(image.Pixels));
    }

    private sealed class Faces(FaceLandmarks? face) : IFaceLandmarkService
    {
        public bool IsAvailable => face is not null;
        public FaceLandmarks? Detect(MediaAsset asset, string? path, MediaTime sourceTime, BgraImage frame) => face;
    }

    private sealed class NoSegmentation : ISegmentationService
    {
        public bool IsAvailable => false;
        public Matte? GetMatte(MediaAsset asset, string? path, MediaTime sourceTime, BgraImage frame, double temporalSmoothing = 0) => null;
        public Task PrecomputeAsync(Project p, Clip c, IReadOnlyDictionary<Guid, string> paths, IProgress<double>? progress = null, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<TrackSample>> TrackPersonAsync(Project p, Clip c, IReadOnlyDictionary<Guid, string> paths, IProgress<double>? progress = null, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<TrackSample>>([]);
        public void ClearCache(Guid assetId) { }
    }
}
