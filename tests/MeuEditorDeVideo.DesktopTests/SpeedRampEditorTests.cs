// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Headless;
using Avalonia.Input;
using MeuEditorDeVideo.Desktop.Controls;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Media;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Editor arrastável da curva de velocidade (Time Warp) no painel do clipe.</summary>
public class SpeedRampEditorTests
{
    private sealed class Recorder : ICommand
    {
        public List<ImmutableList<SpeedPoint>> Calls { get; } = [];
        public SpeedRampEditor? Model { get; set; }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            Calls.Add((ImmutableList<SpeedPoint>)parameter!);
            if (Model is { } m) m.Points = (ImmutableList<SpeedPoint>)parameter!; // o modelo devolve os pontos, como o inspetor faz
        }
    }

    private const double Width = 300;
    private const double Height = 130;

    private static (Avalonia.Controls.Window Window, SpeedRampEditor Editor, Recorder Recorder) Create(params SpeedPoint[] points)
    {
        var recorder = new Recorder();
        var editor = new SpeedRampEditor { Points = [.. points], EditCommand = recorder, Width = Width, Height = Height };
        recorder.Model = editor;
        var window = Ui.Host(editor, Width, Height);
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        return (window, editor, recorder);
    }

    private static void DoubleClick(Avalonia.Controls.Window window, Point p)
    {
        Thread.Sleep(700); // fora do intervalo do clique duplo anterior
        window.MouseDown(p, MouseButton.Left);
        window.MouseUp(p, MouseButton.Left);
        window.MouseDown(p, MouseButton.Left);
        window.MouseUp(p, MouseButton.Left);
    }

    private static Point Screen(SpeedRampEditor editor, SpeedPoint p)
    {
        var w = editor.Bounds.Width - 16;
        var h = editor.Bounds.Height - 16;
        var px = SpeedRampEditing.ToPixel(p, w, h);
        return new Point(8 + px.X, 8 + px.Y);
    }

    [Fact]
    public void Cria_o_controle_com_nome_acessivel_e_mostra_os_pontos()
    {
        Ui.Run(() =>
        {
            var (window, editor, _) = Create(new(0, 1), new(0.5, 3), new(1, 1));
            Assert.Equal("Editor da curva de velocidade", AutomationProperties.GetName(editor));
            Assert.Equal(3, editor.CurrentPoints.Count);
            Assert.True(new FileInfo(Ui.Capture(window, "editor-curva-velocidade")).Length > 300);
            window.Close();
        });
    }

    [Fact]
    public void Arrastar_um_ponto_muda_tempo_e_velocidade_e_avisa_o_modelo_a_cada_passo()
    {
        Ui.Run(() =>
        {
            var (window, editor, recorder) = Create(new(0, 1), new(0.5, 1), new(1, 1));
            var from = Screen(editor, new(0.5, 1));
            var to = Screen(editor, new(0.7, 4));
            window.MouseDown(from, MouseButton.Left);
            window.MouseMove(new Point((from.X + to.X) / 2, (from.Y + to.Y) / 2), RawInputModifiers.LeftMouseButton);
            window.MouseMove(to, RawInputModifiers.LeftMouseButton);
            window.MouseUp(to, MouseButton.Left);
            Assert.True(recorder.Calls.Count >= 2);
            var last = recorder.Calls[^1];
            Assert.Equal(3, last.Count);
            Assert.Equal(0.7, last[1].Position, 2);
            Assert.Equal(4, last[1].Speed, 1);
            Assert.Equal(1, editor.SelectedIndex);
            window.Close();
        });
    }

    [Fact]
    public void Primeiro_e_ultimo_ponto_ficam_nas_bordas_em_X()
    {
        Ui.Run(() =>
        {
            var (window, editor, recorder) = Create(new(0, 1), new(1, 1));
            var from = Screen(editor, new(0, 1));
            window.MouseDown(from, MouseButton.Left);
            window.MouseMove(new Point(from.X + 80, from.Y - 40), RawInputModifiers.LeftMouseButton);
            window.MouseUp(new Point(from.X + 80, from.Y - 40), MouseButton.Left);
            Assert.Equal(0, recorder.Calls[^1][0].Position);
            Assert.True(recorder.Calls[^1][0].Speed > 1);
            window.Close();
        });
    }

    [Fact]
    public void Clique_duplo_no_vazio_cria_ponto_e_no_ponto_remove_mantendo_dois()
    {
        Ui.Run(() =>
        {
            var (window, editor, recorder) = Create(new(0, 1), new(1, 1));
            var empty = Screen(editor, new(0.4, 2));
            DoubleClick(window, empty);
            Assert.Equal(3, recorder.Calls[^1].Count);
            Assert.Equal(1, editor.SelectedIndex);

            var point = Screen(editor, recorder.Calls[^1][1]);
            DoubleClick(window, point);
            Assert.Equal(2, recorder.Calls[^1].Count);

            // Só restam as pontas: nada mais é removido.
            var end = Screen(editor, new(1, 1));
            var before = recorder.Calls.Count;
            DoubleClick(window, end);
            Assert.Equal(2, editor.CurrentPoints.Count);
            Assert.True(recorder.Calls.Count >= before);
            window.Close();
        });
    }

    [Fact]
    public void Teclado_tab_troca_de_ponto_setas_movem_e_delete_remove()
    {
        Ui.Run(() =>
        {
            var (window, editor, recorder) = Create(new(0, 1), new(0.5, 2), new(1, 1));
            editor.Focus();
            Assert.Equal(0, editor.SelectedIndex);
            window.KeyPress(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            Assert.Equal(1, editor.SelectedIndex);
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
            Assert.Equal(0.51, recorder.Calls[^1][1].Position, 3);
            window.KeyPress(Key.Up, RawInputModifiers.None, PhysicalKey.ArrowUp, null);
            Assert.True(recorder.Calls[^1][1].Speed > 2);
            window.KeyPress(Key.Down, RawInputModifiers.Shift, PhysicalKey.ArrowDown, null);
            Assert.True(recorder.Calls[^1][1].Speed < 2.1);
            window.KeyPress(Key.Tab, RawInputModifiers.Shift, PhysicalKey.Tab, null);
            Assert.Equal(0, editor.SelectedIndex);
            window.KeyPress(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            window.KeyPress(Key.Delete, RawInputModifiers.None, PhysicalKey.Delete, null);
            Assert.Equal(2, recorder.Calls[^1].Count);
            window.Close();
        });
    }

    [Fact]
    public void Pontos_novos_do_modelo_atualizam_o_desenho_fora_do_arraste()
    {
        Ui.Run(() =>
        {
            var (window, editor, _) = Create(new(0, 1), new(1, 1));
            editor.Points = [new(0, 0.5), new(0.3, 2), new(1, 1)];
            Assert.Equal(3, editor.CurrentPoints.Count);
            editor.Points = null;
            Assert.Equal(2, editor.CurrentPoints.Count);
            window.Close();
        });
    }

    [Fact]
    public void Inspetor_mostra_curva_reta_sem_curva_e_o_primeiro_arraste_cria_a_curva_num_unico_passo_de_historico()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var timeline = fx.Editor.Timeline!;
            timeline.Select(fx.BeachClip, additive: false);
            var inspector = fx.Editor.Inspector!;
            Assert.Equal(2, inspector.SpeedRampPoints.Count);
            Assert.False(inspector.HasSpeedRamp);

            var points = SpeedRampEditing.Insert(inspector.SpeedRampPoints, 0.5, 1).Points;
            for (var i = 1; i <= 4; i++)
            {
                points = SpeedRampEditing.Move(points, 1, 0.5, 1 + i * 0.5);
                inspector.EditSpeedRampCommand.Execute(points);
            }
            Assert.True(inspector.HasSpeedRamp);
            Assert.Equal(3, inspector.SpeedRampPoints.Count);
            Assert.Equal(3, inspector.SpeedRampPoints[1].Speed, 6);
            Assert.False(string.IsNullOrEmpty(inspector.SpeedPointReadout));
            var clip = timeline.Project!.MainSequence.Tracks.SelectMany(t => t.Clips).First(c => c.Id == fx.BeachClip);
            Assert.Equal(3, clip.SpeedRamp.Count);
            fx.Editor.UndoCommand.Execute(null);
            Assert.False(inspector.HasSpeedRamp);
            Assert.Equal(2, inspector.SpeedRampPoints.Count);
        });
    }
}
