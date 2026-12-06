// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Na Central de IAs Remotas e na Nuvem o aplicativo não pode ser fechado pelo botão X (nem por Alt+F4).</summary>
public class JanelaCentralDeIaTests
{
    public class SemFluxo : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            var type = targetMethod!.ReturnType;
            if (type == typeof(Task<bool>)) return Task.FromResult(true);
            return type == typeof(void) || !type.IsValueType ? null : Activator.CreateInstance(type);
        }
    }

    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    [Fact]
    public void Fechamento_fica_bloqueado_so_enquanto_a_central_de_ia_esta_aberta()
    {
        Ui.Run(() =>
        {
            var shell = new ShellViewModel();
            var window = new MainWindow(shell, DispatchProxy.Create<IProjectWorkflow, SemFluxo>());
            Assert.False(window.CloseBlocked);

            var settings = new DialogsFakes.MemorySettings(new AppSettings());
            var servico = new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService());
            shell.CurrentPage = new CentralDeIaViewModel(servico, new NoNavigation());
            Assert.True(window.CloseBlocked);

            shell.CurrentPage = null;
            Assert.False(window.CloseBlocked);
        });
    }
}
