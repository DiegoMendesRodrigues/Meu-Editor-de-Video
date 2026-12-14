// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.AIEngine.Models;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Presentation.Localization;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>
/// Instalação do modelo de pontos do rosto (Face Mesh V2) pelo próprio quadro Retocar: beleza, maquiagem, desfoque de rostos
/// e acessórios dependem dele. Mesmo caminho dos outros modelos opcionais: catálogo oficial, endereço fixo, SHA-256 conferido
/// e confirmação do usuário antes de baixar.
/// </summary>
public sealed partial class ClipInspectorViewModel
{
    private const string FaceModelId = "facemesh-v2";
    private CatalogModelInstaller? _installer;
    private IModelRegistry? _models;
    private ILogger? _logger;

    [ObservableProperty] public partial bool FaceModelNeedsInstall { get; set; }

    [ObservableProperty] public partial string FaceModelInstallText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallFaceModelCommand))]
    public partial bool IsInstallingFaceModel { get; set; }

    [ObservableProperty] public partial double FaceModelInstallProgress { get; set; }

    private void InitFaceModel(CatalogModelInstaller? installer, IModelRegistry? models, ILogger? logger)
    {
        _installer = installer;
        _models = models;
        _logger = logger;
        if (_models is null) return;
        _models.Changed += OnFaceModelsChanged;
        RefreshFaceModel();
    }

    private void OnFaceModelsChanged(object? sender, EventArgs e) => UiThread.Dispatcher.Post(RefreshFaceModel);

    private void RefreshFaceModel()
    {
        var entry = _models is not null && _installer is not null && !_models.IsAvailable(ModelCapability.FaceLandmarks)
            ? _installer.Catalog.Find(FaceModelId)
            : null;
        FaceModelNeedsInstall = entry is not null;
        FaceModelInstallText = entry is null ? "" : $"Instalar o modelo de pontos do rosto ({ModelItemViewModel.FormatBytes(entry.TotalBytes)})";
    }

    private bool CanInstallFaceModel() => FaceModelNeedsInstall && !IsInstallingFaceModel;

    /// <summary>Baixa e instala o Face Mesh V2 do catálogo oficial, depois de o usuário confirmar.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallFaceModel))]
    private async Task InstallFaceModelAsync()
    {
        if (_installer is null || _models is null || _installer.Catalog.Find(FaceModelId) is not { } entry) return;
        var plan = _installer.Plan([entry.Id]);
        var bytes = _installer.DownloadBytes(plan);
        if (!_dialogs.Confirm("Instalar modelo de IA", $"Baixar e instalar \"{Translator.T(entry.Name)}\"?\n\n"
            + $"Serão baixados {ModelItemViewModel.FormatBytes(bytes)} de huggingface.co, em endereço fixo e com a assinatura SHA-256 conferida. "
            + "Nenhum dado seu é enviado: o vídeo continua somente neste computador.")) return;
        IsInstallingFaceModel = true;
        FaceModelInstallProgress = 0;
        try
        {
            var report = new Progress<ModelInstallProgress>(p => FaceModelInstallProgress = Math.Round(p.TotalBytes > 0 ? 100.0 * p.Bytes / p.TotalBytes : 0));
            await _installer.InstallAsync(plan, report, CancellationToken.None);
            _models.Refresh();
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _logger?.LogWarning(ex, "Falha ao instalar o modelo de pontos do rosto");
            _dialogs.ShowInfo("Instalar modelo de IA", $"Não foi possível instalar o modelo: {ex.Message}");
        }
        finally
        {
            IsInstallingFaceModel = false;
            RefreshFaceModel();
        }
    }
}
