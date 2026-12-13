// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Contornos que mudam de forma no vídeo: reamostrar, alinhar e suavizar no tempo.</summary>
public class MaskMorphTests
{
    private static readonly MaskPoint[] Square = [new(0.2, 0.2), new(0.6, 0.2), new(0.6, 0.6), new(0.2, 0.6)];

    private static bool OnBoundary(MaskPoint p) =>
        (Math.Abs(p.X - 0.2) < 1e-9 || Math.Abs(p.X - 0.6) < 1e-9 || Math.Abs(p.Y - 0.2) < 1e-9 || Math.Abs(p.Y - 0.6) < 1e-9)
        && p.X >= 0.2 - 1e-9 && p.X <= 0.6 + 1e-9 && p.Y >= 0.2 - 1e-9 && p.Y <= 0.6 + 1e-9;

    [Fact]
    public void Reamostrar_da_o_numero_pedido_de_pontos_espacados_pelo_comprimento_sobre_o_mesmo_contorno()
    {
        var r = MaskMorph.Resample(Square, 16);
        Assert.Equal(16, r.Count);
        Assert.All(r, p => Assert.True(OnBoundary(p)));
        Assert.Equal(Square[0], r[0]); // mantém o ponto de partida
        // Perímetro 1,6 / 16 = 0,1 entre pontos consecutivos.
        for (var i = 0; i < r.Count; i++)
        {
            var q = r[(i + 1) % r.Count];
            Assert.Equal(0.1, Math.Sqrt(Math.Pow(q.X - r[i].X, 2) + Math.Pow(q.Y - r[i].Y, 2)), 6);
        }
        Assert.Equal(MaskMorph.TrackedPoints, MaskMorph.Resample(Square).Count);
    }

    [Fact]
    public void Reamostrar_aguenta_contornos_degenerados()
    {
        Assert.Empty(MaskMorph.Resample([], 8));
        Assert.Equal(8, MaskMorph.Resample([new MaskPoint(0.5, 0.5)], 8).Count);
        Assert.All(MaskMorph.Resample([new MaskPoint(0.3, 0.3), new MaskPoint(0.3, 0.3), new MaskPoint(0.3, 0.3)], 8), p => Assert.Equal(new MaskPoint(0.3, 0.3), p));
    }

    [Fact]
    public void Alinhar_desfaz_a_rotacao_do_ponto_de_partida_sem_mudar_a_forma()
    {
        var reference = MaskMorph.Resample(Square, 24);
        var rotated = ImmutableList.CreateRange(Enumerable.Range(0, 24).Select(i => reference[(i + 7) % 24]));
        var aligned = MaskMorph.AlignTo(reference, rotated);
        Assert.Equal(reference, aligned);
        // Contagens diferentes: devolve como veio.
        Assert.Equal(rotated.Take(10), MaskMorph.AlignTo(reference, rotated.Take(10).ToList()));
    }

    [Fact]
    public void Suavizar_faz_a_media_no_tempo_e_preserva_as_pontas_e_a_forma_do_usuario()
    {
        ImmutableList<MaskPoint> At(double x) => [new MaskPoint(x, 0.5), new MaskPoint(x, 0.6), new MaskPoint(x + 0.1, 0.6)];
        var shapes = new[] { At(0.0), At(0.4), At(0.0), At(0.4), At(0.0) }; // zigue-zague (tremor)
        var smooth = MaskMorph.Smooth(shapes);
        Assert.Equal(shapes[0], smooth[0]);
        Assert.Equal(shapes[4], smooth[4]);
        Assert.Equal(0.2, smooth[2][0].X, 9); // ¼·0,4 + ½·0 + ¼·0,4
        Assert.True(Math.Abs(smooth[1][0].X - smooth[2][0].X) < Math.Abs(shapes[1][0].X - shapes[2][0].X));
        // Índice protegido (a forma desenhada pelo usuário) não muda.
        Assert.Equal(shapes[1], MaskMorph.Smooth(shapes, new HashSet<int> { 1 })[1]);
        // Pouco material ou formas de tamanhos diferentes: não mexe.
        Assert.Same(shapes.Take(2).ToList()[0], MaskMorph.Smooth(shapes.Take(2).ToList())[0]);
        var mixed = new[] { At(0), Square.ToImmutableList(), At(0.2) };
        Assert.Equal(mixed[1], MaskMorph.Smooth(mixed)[1]);
    }
}
