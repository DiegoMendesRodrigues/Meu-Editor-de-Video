// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Opção do filtro de tipo de resultado da biblioteca; <paramref name="Kind"/> nulo = todos. A quantidade é atualizada no próprio item (a seleção não se perde).</summary>
public sealed partial class FiltroTipo(string? kind, string name) : ObservableObject
{
    public string? Kind { get; } = kind;

    public string Name { get; } = name;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CountText))]
    public partial int Count { get; set; }

    /// <summary>"(quantidade)": mostrada à esquerda do nome, menor e em azul escuro.</summary>
    public string CountText => $"({Count})";

    /// <summary>Texto lido por leitores de tela: "(quantidade) nome".</summary>
    public override string ToString() => $"{CountText} {Name}";
}

/// <summary>Linha da biblioteca: data e hora, "modelo - provedor - tipo - nome do arquivo recebido".</summary>
public sealed partial class BibliotecaItemViewModel(LibraryEntry entry) : ObservableObject
{
    public LibraryEntry Entry { get; } = entry;

    /// <summary>Miniatura do que está guardado (vazia para áudio e até a leitura terminar).</summary>
    [ObservableProperty]
    public partial MeuEditorDeVideo.Core.Media.BgraImage? Thumbnail { get; set; }

    /// <summary>Áudio não tem imagem: a lista mostra um ícone no lugar.</summary>
    public bool IsAudio => Entry.Kind == nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Audio);

    public bool HasThumbnail => Thumbnail is not null;

    /// <summary>Ícone mostrado enquanto não há miniatura: nota musical (áudio), câmera (vídeo e GIF animado) ou imagem.</summary>
    public string FallbackGlyph => Entry.Kind switch
    {
        MeuEditorDeVideo.Application.AI.GeneratedMediaValidator.TextKind => "",
        nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Audio) => "",
        nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Video) or nameof(MeuEditorDeVideo.Domain.Model.MediaKind.AnimatedGif) => "",
        _ => "",
    };

    partial void OnThumbnailChanged(MeuEditorDeVideo.Core.Media.BgraImage? value) => OnPropertyChanged(nameof(HasThumbnail));

    public string WhenText => Entry.At.ToLocalTime().ToString("g", System.Globalization.CultureInfo.CurrentCulture);

    public string LeftText => string.Join(" - ", new[] { Entry.ModelName, Entry.ProviderName, CentralDeIaServico.FileKindName(Entry.Kind), Entry.ApiName }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

/// <summary>
/// Biblioteca de resultados das IAs: tudo o que as IAs remotas geraram e foi baixado, compartilhado por todos os projetos. Filtros
/// de datas, provedor e tipo; cada linha pode ir para a linha da biblioteca (visualizador), para a linha do tempo ou ser excluída.
/// </summary>
public sealed partial class BibliotecaViewModel : SecaoCentralDeIaViewModel
{
    private bool _loading;

    public BibliotecaViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page) => Refresh();

    public override string Title => "Biblioteca";

    public ObservableCollection<BibliotecaItemViewModel> Items { get; } = [];

    public ObservableCollection<FiltroProvedor> ProviderOptions { get; } = [];

    public ObservableCollection<FiltroTipo> KindOptions { get; } = [];

    /// <summary>Início do intervalo (padrão: primeiro dia do mês atual).</summary>
    [ObservableProperty]
    public partial DateTime? DateFrom { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>Fim do intervalo, inclusive (padrão: hoje).</summary>
    [ObservableProperty]
    public partial DateTime? DateTo { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial FiltroProvedor? SelectedProvider { get; set; }

    [ObservableProperty]
    public partial FiltroTipo? SelectedKind { get; set; }

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    /// <summary>Visualizador próprio da Biblioteca (monitor e linha de tarefas separados dos da aba Tarefas); nulo fora da página.</summary>
    [ObservableProperty]
    public partial VisualizadorDeTestes? Viewer { get; set; }

    public bool CanInsert => Servico.CanInsert;

    partial void OnDateFromChanged(DateTime? value) => Refresh();

    partial void OnDateToChanged(DateTime? value) => Refresh();

    partial void OnSelectedProviderChanged(FiltroProvedor? value) => Refresh();

    partial void OnSelectedKindChanged(FiltroTipo? value) => Refresh();

    public override void Refresh()
    {
        if (_loading) return;
        _loading = true;
        try
        {
            if (ProviderOptions.Count != Servico.Catalog.Providers.Count + 1)
            {
                var keep = SelectedProvider?.Id;
                ProviderOptions.Clear();
                ProviderOptions.Add(new FiltroProvedor(null, Translator.T("Todos os provedores")));
                foreach (var p in Servico.Catalog.Providers.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)) ProviderOptions.Add(new FiltroProvedor(p.Id, CentralDeIaTexto.ProviderLabel(p.Name)));
                SelectedProvider = ProviderOptions.FirstOrDefault(o => o.Id == keep) ?? ProviderOptions[0];
            }
            var from = DateFrom ?? DateTime.MinValue.AddYears(1);
            var to = (DateTo ?? DateTime.MaxValue.AddYears(-1).Date).Date.AddDays(1);
            if (to <= from) to = from.Date.AddDays(1);
            var offset = DateTimeOffset.Now.Offset;
            var fromOffset = new DateTimeOffset(from.Date, offset);
            var toOffset = new DateTimeOffset(to, offset);
            // Quantidades por tipo: dentro das datas e do provedor escolhidos (o filtro de tipo não entra na própria conta).
            var inRange = Servico.LibraryEntries(fromOffset, toOffset, SelectedProvider?.Id, null);
            if (KindOptions.Count == 0)
            {
                KindOptions.Add(new FiltroTipo(null, Translator.T("Todos os tipos")));
                foreach (var kind in new[] { nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Video), nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Audio), nameof(MeuEditorDeVideo.Domain.Model.MediaKind.Image), nameof(MeuEditorDeVideo.Domain.Model.MediaKind.AnimatedGif), MeuEditorDeVideo.Application.AI.GeneratedMediaValidator.TextKind })
                    KindOptions.Add(new FiltroTipo(kind, CentralDeIaServico.FileKindName(kind)));
                SelectedKind = KindOptions[0];
            }
            foreach (var option in KindOptions) option.Count = option.Kind is null ? inRange.Count : inRange.Count(e => e.Kind == option.Kind);
            var entries = Servico.LibraryEntries(fromOffset, toOffset, SelectedProvider?.Id, SelectedKind?.Kind);
            Items.Clear();
            foreach (var e in entries)
            {
                var item = new BibliotecaItemViewModel(e);
                Items.Add(item);
                _ = LoadThumbnailAsync(item);
            }
            Empty = Items.Count == 0 ? Translator.T("Nenhum resultado na biblioteca neste período.") : "";
        }
        finally
        {
            _loading = false;
        }
        OnPropertyChanged(nameof(CanInsert));
    }

    private async Task LoadThumbnailAsync(BibliotecaItemViewModel item)
    {
        try
        {
            item.Thumbnail = await Servico.LibraryThumbnailAsync(item.Entry, 160);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // sem miniatura: o ícone do tipo continua no lugar
        }
    }

    [RelayCommand]
    private void Delete(BibliotecaItemViewModel item)
    {
        var message = Servico.RemoveLibraryEntry(item.Entry.Id);
        if (message.Length > 0) Message = message;
        Refresh();
    }

    [RelayCommand]
    private async Task AddToLineAsync(BibliotecaItemViewModel item) => Message = await Servico.AddLibraryEntryToViewerAsync(item.Entry, Viewer);

    [RelayCommand]
    private async Task InsertAsync(BibliotecaItemViewModel item) => Message = await Servico.InsertLibraryEntryAsync(item.Entry);
}
