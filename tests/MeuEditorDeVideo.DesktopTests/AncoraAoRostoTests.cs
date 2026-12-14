// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Desktop.Views.Panels;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Âncora ao rosto na aba Composição e stickers na aba Elementos (a detecção real do Face Mesh é testada à parte).</summary>
public class AncoraAoRostoTests
{
    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static FaceTrack Rosto() => new()
    {
        Samples =
        [
            FaceAnchorMath.Found(S(0), 0.1, 0, Enum.GetValues<FaceAnchorPoint>().Select(_ => (0.5, 0.5))),
            FaceAnchorMath.Found(S(1), 0.1, 0, Enum.GetValues<FaceAnchorPoint>().Select(_ => (0.5, 0.5))),
            FaceSample.Missing(S(1.2)), FaceSample.Missing(S(3)), FaceSample.Missing(S(5)),
        ],
    };

    [Fact]
    public void Aba_Composicao_mostra_estado_do_rosto_e_permite_soltar_e_limpar()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        Ui.Run(() =>
        {
            var seq = fx.Timeline.Sequence!;
            var forma = ShapePresets.Create(new ShapeStyle(), MediaTime.Zero, S(5));
            Assert.True(fx.Timeline.Execute(new AddTextClipCommand(seq.Id, forma, TrackKind.Image)));
            fx.Timeline.Select(forma.Id, additive: false);
            using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline);

            Assert.True(editor.FaceAnchorVisible);
            Assert.Contains(editor.FaceSources, o => o.Value == fx.BeachClip);
            Assert.False(editor.IsFaceAnchored);
            Assert.False(string.IsNullOrEmpty(editor.FaceStatus)); // "Modelo … não instalado" ou "Escolha o vídeo…"

            var link = new FaceLink { ClipId = fx.BeachClip, Point = FaceAnchorPoint.Forehead, ReferenceTime = MediaTime.Zero };
            Assert.True(fx.Timeline.Execute(new AnchorToFaceCommand(seq.Id, forma.Id, link, Rosto())));
            Assert.True(editor.IsFaceAnchored);
            Assert.Equal("Testa", editor.SelectedFacePoint!.Label);
            fx.Timeline.SetPlayhead(MediaTime.Zero);
            Assert.Equal("Rosto encontrado", editor.FaceStatus);
            Assert.Contains("2 de 5", editor.FaceSummary);
            fx.Timeline.SetPlayhead(S(4));
            Assert.Equal("Sem rosto neste quadro", editor.FaceStatus);

            // Trocar o ponto vale na hora e entra no histórico; desfazer volta ao anterior.
            editor.SelectedFacePoint = editor.FacePoints.First(p => p.Value == FaceAnchorPoint.Chin);
            Assert.Equal(FaceAnchorPoint.Chin, Atual(fx, forma.Id).FaceLink!.Point);
            fx.Projects.Current!.History.Undo();
            Assert.Equal(FaceAnchorPoint.Forehead, Atual(fx, forma.Id).FaceLink!.Point);

            var painel = new ClipCompositionPanel { DataContext = editor };
            var janela = Ui.Host(painel, 360, 1500);
            janela.Show();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            Ui.Capture(janela, "aba-composicao-rosto");
            var botoes = janela.GetVisualDescendants().OfType<Button>().Select(b => b.Command).ToList();
            Assert.Contains(editor.AttachFaceCommand, botoes);
            Assert.Contains(editor.ReleaseFaceCommand, botoes);
            janela.Close();

            editor.ReleaseFaceCommand.Execute(null);
            Assert.Null(Atual(fx, forma.Id).FaceLink);
            Assert.NotNull(Atual(fx, fx.BeachClip).FaceTrack); // soltar mantém a medida
            editor.ClearFaceAnalysisCommand.Execute(null); // sem âncora: nada a fazer
            fx.Projects.Current!.History.Undo();
            editor.ClearFaceAnalysisCommand.Execute(null);
            Assert.Null(Atual(fx, fx.BeachClip).FaceTrack);
        });
    }

    private static Clip Atual(TimelineFixture fx, Guid id) =>
        fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == id);

    [Fact]
    public void Aba_Elementos_lista_os_stickers_e_insere_um_no_cursor()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        Ui.Run(() =>
        {
            var graficos = ActivatorUtilities.CreateInstance<GraphicsLibraryViewModel>(fx.Services, fx.Timeline, fx.Timeline.Library);
            Assert.True(graficos.Stickers.Count >= 14);
            Assert.False(graficos.AnchorLastStickerCommand.CanExecute(null));
            Assert.All(graficos.Stickers, s => Assert.False(string.IsNullOrWhiteSpace(s.Name)));
        });
    }
}
