// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Application.Languages;
using MeuEditorDeVideo.Core.Languages;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;

namespace MeuEditorDeVideo.Presentation.ViewModels;

/// <summary>Pacote publicado no site, na lista "Disponíveis no site".</summary>
public sealed class AvailableLanguageItem(LanguagePackInfo pack, bool update, LanguagePacksViewModel owner)
{
    public LanguagePackInfo Pack { get; } = pack;
    public string Name => Pack.Name;
    public string Code => $"({Pack.Code})";

    /// <summary>"Versão 1.0.0 · 2.7 MB · 100% traduzido".</summary>
    public string Details => Translator.F("Versão {0} · {1} · {2}% traduzido", Pack.Version,
        (Pack.Size / 1_048_576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB", Pack.Coverage);

    public string ActionText => Translator.T(update ? "Atualizar" : "Instalar");

    /// <summary>Nome lido pelos leitores de tela.</summary>
    public string AccessibleName => Translator.F("{0}, {1}", ActionText, Pack.Name);

    public IAsyncRelayCommand InstallCommand => owner.InstallCommand;

    public override string ToString() => Pack.Name;
}

/// <summary>Idioma já instalado, na lista "Instalados".</summary>
public sealed class InstalledLanguageItem(InstalledLanguage language, LanguagePacksViewModel owner)
{
    public InstalledLanguage Language { get; } = language;
    public string Name => Language.Name;
    public string Code => $"({Language.Code})";
    public string Details => Translator.F("Versão {0}", Language.Version);
    public string RemoveText => Translator.T("Remover");
    public string AccessibleName => Translator.F("Remover o idioma {0}", Language.Name);

    /// <summary>O idioma em uso não pode ser removido.</summary>
    public bool CanRemove => !string.Equals(Language.Code, Translator.Language, StringComparison.OrdinalIgnoreCase);

    public IRelayCommand RemoveCommand => owner.RemoveCommand;

    public override string ToString() => Language.Name;
}

/// <summary>
/// Janela "Idiomas do Meu Editor de Vídeos" (Configurações › Instalar um novo idioma): lista os pacotes do site, instala o
/// escolhido e avisa quem abriu a janela para aplicá-lo na hora.
/// </summary>
public sealed partial class LanguagePacksViewModel(LanguagePackInstaller installer) : ObservableObject, IDisposable
{
    private CancellationTokenSource? _cancel;

    public ObservableCollection<InstalledLanguageItem> Installed { get; } = [];

    public ObservableCollection<AvailableLanguageItem> Available { get; } = [];

    public string Notice => Translator.T("Instale idiomas publicados no site do aplicativo. Cada pacote é conferido antes de ser instalado.");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(InstallCommand))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial double Percent { get; set; }

    [ObservableProperty]
    public partial string Status { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoAvailable))]
    public partial bool IsLoaded { get; set; }

    /// <summary>Instalação em andamento: a tela mostra a janela "Aguarde a instalação…" até terminar.</summary>
    [ObservableProperty]
    public partial bool IsInstalling { get; set; }

    public string WaitMessage => Translator.T("Aguarde a instalação…");

    public bool IsIdle => !IsBusy;

    public bool HasNoInstalled => Installed.Count == 0;

    public bool HasNoAvailable => IsLoaded && Available.Count == 0;

    /// <summary>Código do idioma recém-instalado (o dono da janela o aplica e fecha).</summary>
    public string? InstalledCode { get; private set; }

    /// <summary>Instalação concluída: quem abriu a janela aplica o idioma.</summary>
    public event EventHandler<string>? LanguageInstalled;

    /// <summary>Lê os idiomas instalados e consulta o site.</summary>
    [RelayCommand]
    public async Task RefreshAsync()
    {
        ReloadInstalled();
        IsBusy = true;
        Status = Translator.T("Consultando o site…");
        try
        {
            var packs = await installer.ListAvailableAsync();
            Available.Clear();
            foreach (var pack in packs)
            {
                var installed = LanguagePackStore.Find(pack.Code);
                if (installed is not null && !IsNewer(pack.Version, installed.Version)) continue;
                if (SupportedLanguagesIsBuiltIn(pack.Code)) continue;
                Available.Add(new AvailableLanguageItem(pack, update: installed is not null, this));
            }
            IsLoaded = true;
            Status = Available.Count == 0 ? "" : Translator.F("{0} idioma(s) disponível(is) no site.", Available.Count);
        }
        catch (IOException ex)
        {
            Status = ex.Message;
            IsLoaded = false; // sem lista não há "nenhum idioma novo": só a mensagem do erro
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(HasNoAvailable));
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task InstallAsync(AvailableLanguageItem? item)
    {
        if (item is null) return;
        IsBusy = true;
        IsInstalling = true;
        Percent = 0;
        Status = Translator.F("Baixando {0}…", item.Name);
        _cancel = new CancellationTokenSource();
        string? installedNow = null;
        try
        {
            var progress = new Progress<double>(p =>
            {
                Percent = p;
                Status = p < 96 ? Translator.F("Baixando {0}… {1}%", item.Name, (int)p) : Translator.F("Instalando {0}…", item.Name);
            });
            var language = await installer.InstallAsync(item.Pack, progress, _cancel.Token);
            ReloadInstalled();
            Status = Translator.F("{0} instalado.", language.Name);
            InstalledCode = language.Code;
            installedNow = language.Code;
        }
        catch (OperationCanceledException)
        {
            Status = Translator.T("Instalação cancelada.");
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or UnauthorizedAccessException)
        {
            Status = Translator.F("Não foi possível instalar {0}: {1}", item.Name, ex.Message);
        }
        finally
        {
            _cancel?.Dispose();
            _cancel = null;
            IsBusy = false;
            IsInstalling = false;
        }
        // Só depois de parar de trabalhar: quem abriu a janela aplica o idioma e fecha (sem perguntar sobre "instalação em andamento").
        if (installedNow is not null) LanguageInstalled?.Invoke(this, installedNow);
    }

    [RelayCommand]
    public void Remove(InstalledLanguageItem? item)
    {
        if (item is null || !item.CanRemove) return;
        try
        {
            installer.Remove(item.Language.Code);
            Status = Translator.F("{0} removido.", item.Name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Status = Translator.F("Não foi possível remover {0}: {1}", item.Name, ex.Message);
        }
        ReloadInstalled();
    }

    [RelayCommand]
    public void Cancel() => _cancel?.Cancel();

    private void ReloadInstalled()
    {
        Installed.Clear();
        foreach (var l in LanguagePackStore.Installed) Installed.Add(new InstalledLanguageItem(l, this));
        OnPropertyChanged(nameof(HasNoInstalled));
    }

    private static bool SupportedLanguagesIsBuiltIn(string code) => Core.Abstractions.SupportedLanguages.IsBuiltIn(code);

    /// <summary>Versão do site mais nova que a instalada (comparação numérica; sem número, texto diferente conta como nova).</summary>
    public static bool IsNewer(string available, string installed) =>
        Version.TryParse(available, out var a) && Version.TryParse(installed, out var i) ? a > i : !string.Equals(available, installed, StringComparison.Ordinal);

    public void Dispose()
    {
        _cancel?.Cancel();
        _cancel?.Dispose();
    }
}
