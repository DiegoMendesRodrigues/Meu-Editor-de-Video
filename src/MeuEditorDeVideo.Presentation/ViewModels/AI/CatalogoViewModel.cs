// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Item marcável de um filtro do catálogo.</summary>
public sealed partial class FiltroItem(string key, string name, int count, Action changed) : ObservableObject
{
    public string Key { get; } = key;

    public string Name { get; } = name;

    public string Label { get; } = $"{name} ({count})";

    [ObservableProperty]
    public partial bool IsChecked { get; set; }

    partial void OnIsCheckedChanged(bool value) => changed();
}

/// <summary>Um modelo do catálogo. Aparece uma única vez, com as opções de acesso de cada provedor.</summary>
public sealed class ModeloLinhaViewModel : ObservableObject
{
    private readonly CentralDeIaServico _servico;

    public ModeloLinhaViewModel(CloudModel model, IReadOnlyList<AcessoInfo> accesses, CentralDeIaServico servico)
    {
        _servico = servico;
        Model = model;
        Manufacturer = accesses.Select(a => a.Manufacturer?.Name).FirstOrDefault(n => n is not null) ?? "";
        Accesses = [.. accesses.Select(a => new AcessoViewModel(a, servico))];
    }

    public CloudModel Model { get; }

    public string Name => Translator.T(Model.Name);

    public string Manufacturer { get; }

    public string Categories => string.Join(", ", Model.Categories.Select(CentralDeIaTexto.Category));

    public IReadOnlyList<AcessoViewModel> Accesses { get; }

    /// <summary>"Habilitado" quando algum acesso (provedor com chave) pode ser usado agora; senão, "Não habilitado".</summary>
    public bool IsEnabled => Accesses.Any(a => a.CanUse);

    public string EnabledText => IsEnabled ? "Habilitado" : "Não habilitado";

    /// <summary>O usuário escondeu este modelo das listas de uso.</summary>
    public bool IsHidden => _servico.IsModelHidden(Model.Id);

    public void Refresh()
    {
        foreach (var a in Accesses) a.Refresh();
        OnPropertyChanged(nameof(IsEnabled));
        OnPropertyChanged(nameof(EnabledText));
        OnPropertyChanged(nameof(IsHidden));
    }

    public string ProvidersText => string.Join(", ", Accesses.Select(a => a.Info.ProviderLabel));

    public IReadOnlyList<string> CapabilityIds => [.. Accesses.SelectMany(a => a.Info.DeclaredCapabilities).Distinct()];

    public string CapabilitiesText => string.Join(" · ", CapabilityIds.Select(CentralDeIaTexto.Capability));

    /// <summary>Menor preço entre os acessos utilizáveis (cada um na sua unidade; aqui só o texto do mais barato por unidade).</summary>
    public string PriceText => Accesses.Any(a => a.Info.Price is not null)
        ? string.Join(" / ", Accesses.Where(a => a.Info.Price is not null).GroupBy(a => a.Info.Price!.Unit)
            .Select(g => Translator.F("a partir de {0}/{1}", CentralDeIaTexto.Money(g.Min(a => a.Info.Price!.UnitPrice), g.First().Info.Price!.Currency), CentralDeIaTexto.Unit(g.Key))))
        : Translator.T("Preço desconhecido");

    public decimal? SortPrice => Accesses.Where(a => a.Info.Price is not null).Select(a => (decimal?)a.Info.Price!.UnitPrice).Min();
}

/// <summary>Opção de acesso a um modelo, com o selo de envio e o motivo de estar bloqueada, se estiver.</summary>
public sealed class AcessoViewModel(AcessoInfo info, CentralDeIaServico servico) : ObservableObject
{
    /// <summary>Reavalia o bloqueio (nuvem ligada ou desligada, provedor, chave) sem recriar a tela.</summary>
    public void Refresh()
    {
        OnPropertyChanged(nameof(BlockedReason));
        OnPropertyChanged(nameof(CanUse));
        OnPropertyChanged(nameof(EnabledText));
    }

    public string EnabledText => CanUse ? "Habilitado" : "Não habilitado";

    public AcessoInfo Info { get; } = info;

    public string ProviderName => Info.ProviderLabel;

    public string PriceText => Info.PriceText;

    public string AvailabilityText => Info.AvailabilityText;

    public OrigemSelo Badge => OrigemSelo.Cloud(Info.ProviderLabel);

    public string CapabilitiesText => string.Join(", ", Info.DeclaredCapabilities.Select(CentralDeIaTexto.Capability));

    /// <summary>Por que este acesso não pode ser usado agora (vazio = pode).</summary>
    public string BlockedReason
    {
        get
        {
            if (!Info.IsUsable || !servico.HasAdapter(Info.Provider.Id)) return "Aguardando validação: ainda não pode ser usado.";
            var access = servico.Access(Info.Provider.Id);
            return access == CloudAiAccess.Allowed ? "" : CentralDeIaServico.AccessText(access);
        }
    }

    public bool CanUse => BlockedReason.Length == 0;

    /// <summary>Texto da opção na caixa de seleção: "Provedor - valor".</summary>
    public string OptionText => $"{ProviderName} - {PriceText}";

    public override string ToString() => $"{ProviderName} — {PriceText}";
}

public sealed partial class CatalogoViewModel : SecaoCentralDeIaViewModel
{
    private bool _loading;
    private readonly IReadOnlyList<ModeloLinhaViewModel> _all;

    public CatalogoViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page)
    {
        _loading = true;
        var all = servico.Accesses;
        _all = [.. all.GroupBy(a => a.Model.Id).Select(g => new ModeloLinhaViewModel(g.First().Model, [.. g], servico))];
        ProviderFilters = [.. servico.Catalog.Providers.Select(p => new FiltroItem(p.Id, CentralDeIaTexto.ProviderLabel(p.Name), all.Where(a => a.Provider.Id == p.Id).Select(a => a.Model.Id).Distinct().Count(), Apply)).OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase)];
        CategoryFilters = [.. all.SelectMany(a => a.Model.Categories).Distinct().Order().Select(c => new FiltroItem(c, CentralDeIaTexto.Category(c), all.Where(a => a.Model.Categories.Contains(c)).Select(a => a.Model.Id).Distinct().Count(), Apply)).OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase)];
        CapabilityFilters = [.. all.SelectMany(a => a.DeclaredCapabilities).Distinct().Order().Select(c => new FiltroItem(c, CentralDeIaTexto.Capability(c), all.Where(a => a.DeclaredCapabilities.Contains(c)).Select(a => a.Model.Id).Distinct().Count(), Apply)).OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase)];
        ShowOptions = ["Todos os modelos", "Habilitados", "Não habilitados", "Ocultos"];
        SelectedShow = ShowOptions[1]; // abre em "Habilitados"
        SortOptions = ["Nome", "Preço (menor)", "Preço (maior)"];
        SelectedSort = SortOptions[0];
        _loading = false;
        Apply();
    }

    public override string Title => "Catálogo de modelos";

    public ObservableCollection<FiltroItem> ProviderFilters { get; }

    // ---- seções de filtro que o usuário abre e fecha pelo triângulo (Provedor começa fechada) ----

    [ObservableProperty]
    public partial bool CategoryOpen { get; set; } = true;

    [ObservableProperty]
    public partial bool CapabilityOpen { get; set; } = true;

    [ObservableProperty]
    public partial bool ProviderOpen { get; set; }

    public string CategoryGlyph => Glyph(CategoryOpen);

    public string CapabilityGlyph => Glyph(CapabilityOpen);

    public string ProviderGlyph => Glyph(ProviderOpen);

    private static string Glyph(bool open) => open ? "\u25BE" : "\u25B8";

    partial void OnCategoryOpenChanged(bool value) => OnPropertyChanged(nameof(CategoryGlyph));

    partial void OnCapabilityOpenChanged(bool value) => OnPropertyChanged(nameof(CapabilityGlyph));

    partial void OnProviderOpenChanged(bool value) => OnPropertyChanged(nameof(ProviderGlyph));

    [RelayCommand]
    private void ToggleCategory() => CategoryOpen = !CategoryOpen;

    [RelayCommand]
    private void ToggleCapability() => CapabilityOpen = !CapabilityOpen;

    [RelayCommand]
    private void ToggleProvider() => ProviderOpen = !ProviderOpen;

    public ObservableCollection<FiltroItem> CategoryFilters { get; }

    public ObservableCollection<FiltroItem> CapabilityFilters { get; }

    /// <summary>Opções de "Exibir:": todos, só os habilitados (algum acesso pronto para uso) ou só os não habilitados.</summary>
    public IReadOnlyList<string> ShowOptions { get; }

    public IReadOnlyList<string> SortOptions { get; }

    public ObservableCollection<ModeloLinhaViewModel> Rows { get; } = [];

    [ObservableProperty]
    public partial string Search { get; set; } = "";

    [ObservableProperty]
    public partial string SelectedShow { get; set; } = "";

    [ObservableProperty]
    public partial string SelectedSort { get; set; } = "";


    [ObservableProperty]
    public partial ModeloLinhaViewModel? SelectedRow { get; set; }

    [ObservableProperty]
    public partial ModeloDetalheViewModel? Detail { get; set; }

    partial void OnSearchChanged(string value) => Apply();

    partial void OnSelectedSortChanged(string value) => Apply();

    partial void OnSelectedShowChanged(string value) => Apply();

    partial void OnSelectedRowChanged(ModeloLinhaViewModel? value) => Detail = value is null ? null : new ModeloDetalheViewModel(value, Servico);

    public override void Refresh()
    {
        foreach (var r in _all) r.Refresh();
        // Habilitar ou desabilitar um provedor muda quem aparece em "Habilitados" e em "Não habilitados".
        if (SelectedShow != ShowOptions[0]) Apply();
    }

    /// <summary>Filtros: sem nenhum item marcado num grupo, o grupo não filtra; marcados, o modelo precisa casar com algum.</summary>
    private void Apply()
    {
        if (_loading) return;
        var providers = ProviderFilters.Where(f => f.IsChecked).Select(f => f.Key).ToHashSet();
        var categories = CategoryFilters.Where(f => f.IsChecked).Select(f => f.Key).ToHashSet();
        var capabilities = CapabilityFilters.Where(f => f.IsChecked).Select(f => f.Key).ToHashSet();
        var text = Search.Trim();

        var groups = _all;
        var filtered = groups.Where(r =>
            (providers.Count == 0 || r.Accesses.Any(a => providers.Contains(a.Info.Provider.Id)))
            && (categories.Count == 0 || r.Model.Categories.Any(categories.Contains))
            && (capabilities.Count == 0 || r.CapabilityIds.Any(capabilities.Contains))
            && (SelectedShow == ShowOptions[3] ? r.IsHidden : SelectedShow == ShowOptions[0] || !r.IsHidden)
            && (SelectedShow == ShowOptions[3] || (SelectedShow == ShowOptions[1] ? r.IsEnabled : SelectedShow != ShowOptions[2] || !r.IsEnabled))
            && (text.Length == 0 || Matches(r, text)));
        filtered = SelectedSort switch
        {
            "Preço (menor)" => filtered.OrderBy(r => r.SortPrice ?? decimal.MaxValue),
            "Preço (maior)" => filtered.OrderByDescending(r => r.SortPrice ?? -1),
            _ => filtered.OrderBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase),
        };
        Rows.Clear();
        foreach (var r in filtered) Rows.Add(r);
    }

    private static bool Matches(ModeloLinhaViewModel r, string text) =>
        Contains(r.Name, text) || Contains(r.Model.Description, text) || Contains(r.Categories, text) || Contains(r.CapabilitiesText, text) || Contains(r.ProvidersText, text);

    private static bool Contains(string? source, string text) =>
        source is not null && CultureInfo.CurrentCulture.CompareInfo.IndexOf(source, text, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    [RelayCommand]
    private void ClearFilters()
    {
        _loading = true;
        foreach (var f in ProviderFilters.Concat(CategoryFilters).Concat(CapabilityFilters)) f.IsChecked = false;
        Search = "";
        SelectedShow = ShowOptions[1];
        _loading = false;
        Apply();
    }

    /// <summary>Mostra só o que atende uma capacidade (atalho da visão geral).</summary>
    public void FilterByCapability(string capabilityId)
    {
        _loading = true;
        foreach (var f in ProviderFilters.Concat(CategoryFilters).Concat(CapabilityFilters)) f.IsChecked = false;
        Search = "";
        foreach (var f in CapabilityFilters) f.IsChecked = f.Key == capabilityId;
        _loading = false;
        Apply();
    }
}

/// <summary>Detalhe do modelo escolhido: acessos de cada provedor e o formulário do acesso selecionado.</summary>
public sealed partial class ModeloDetalheViewModel : ObservableObject
{
    private readonly CentralDeIaServico _servico;

    public ModeloDetalheViewModel(ModeloLinhaViewModel row, CentralDeIaServico servico)
    {
        _servico = servico;
        Row = row;
        // Do mais barato ao mais caro (sem preço conhecido por último); o inicial é o mais barato que pode ser usado.
        OrderedAccesses = [.. row.Accesses.OrderBy(a => a.Info.Price?.UnitPrice ?? decimal.MaxValue)];
        SelectedAccess = OrderedAccesses.FirstOrDefault(a => a.CanUse) ?? OrderedAccesses.FirstOrDefault();
    }

    /// <summary>Acessos do modelo, do mais barato ao mais caro: as opções da caixa de seleção.</summary>
    public IReadOnlyList<AcessoViewModel> OrderedAccesses { get; }

    public ModeloLinhaViewModel Row { get; }

    /// <summary>Texto do botão: esconde o modelo das listas de uso ou o mostra de volta.</summary>
    public string HideButtonText => Row.IsHidden ? Translator.T("Mostrar este modelo nas listas") : Translator.T("Ocultar este modelo das listas");

    [RelayCommand]
    private async Task ToggleHiddenAsync()
    {
        await _servico.SetModelHiddenAsync(Row.Model.Id, !Row.IsHidden);
        Row.Refresh();
        OnPropertyChanged(nameof(HideButtonText));
    }

    public string Description => Row.Model.Description ?? "";

    [ObservableProperty]
    public partial AcessoViewModel? SelectedAccess { get; set; }

    [ObservableProperty]
    public partial FormularioEndpointViewModel? Form { get; set; }

    partial void OnSelectedAccessChanged(AcessoViewModel? value) =>
        Form = value is { Info.Endpoint: not null, Info.IsUsable: true } && _servico.HasAdapter(value.Info.Provider.Id) ? new FormularioEndpointViewModel(value, _servico) : null;
}

// ================================================================== Formulário do endpoint

/// <summary>Campo do formulário, montado a partir de um <see cref="CloudEndpointParameter"/>.</summary>
public sealed partial class CampoViewModel : ObservableObject
{
    private readonly Func<IReadOnlyList<string>>? _picker;
    private readonly Func<IReadOnlyList<ItemDaBiblioteca>>? _library;
    private readonly Func<Task<(IReadOnlyList<ProviderFieldOption> Items, string? Problem)>>? _loadOptions;

    public CampoViewModel(CloudEndpointParameter parameter, Func<IReadOnlyList<string>>? picker = null, Func<IReadOnlyList<ItemDaBiblioteca>>? library = null,
        Func<Task<(IReadOnlyList<ProviderFieldOption> Items, string? Problem)>>? loadOptions = null)
    {
        Parameter = parameter;
        _picker = picker;
        _library = library;
        _loadOptions = loadOptions;
        Value = parameter.Default ?? "";
        LoadLibrary();
    }

    /// <summary>Mídias do projeto aberto que este campo aceita (atualizada ao abrir a lista).</summary>
    public ObservableCollection<ItemDaBiblioteca> LibraryItems { get; } = [];

    public bool HasLibraryItems => LibraryItems.Count > 0;

    [RelayCommand]
    private void LoadLibrary()
    {
        LibraryItems.Clear();
        if (_library is not null)
            foreach (var item in _library()) LibraryItems.Add(item);
        OnPropertyChanged(nameof(HasLibraryItems));
    }

    [RelayCommand]
    private void AddFromLibrary(ItemDaBiblioteca? item)
    {
        if (item is not null) Apply([item.Path]);
    }

    // ---- Opções que o provedor lista (por exemplo, as vozes da HeyGen no voice_id) ----

    /// <summary>O provedor sabe listar as opções deste campo: aparece o botão para carregá-las (só quando o usuário clica).</summary>
    public bool CanLoadOptions => _loadOptions is not null && IsSingleLineText;

    /// <summary>Opções carregadas do provedor; escolher uma preenche o campo (que continua aceitando um valor digitado).</summary>
    public ObservableCollection<SugestaoViewModel> Suggestions { get; } = [];

    public bool HasSuggestions => Suggestions.Count > 0;

    [ObservableProperty]
    public partial SugestaoViewModel? SelectedSuggestion { get; set; }

    [ObservableProperty]
    public partial bool IsLoadingOptions { get; set; }

    [ObservableProperty]
    public partial string OptionsMessage { get; set; } = "";

    partial void OnSelectedSuggestionChanged(SugestaoViewModel? value)
    {
        if (value is not null && Value != value.Value) Value = value.Value;
    }

    [RelayCommand]
    private async Task LoadOptionsAsync()
    {
        if (_loadOptions is null || IsLoadingOptions) return;
        IsLoadingOptions = true;
        OptionsMessage = "";
        try
        {
            var (items, problem) = await _loadOptions();
            Suggestions.Clear();
            foreach (var item in items)
                Suggestions.Add(new SugestaoViewModel(item.Value, item.Label, item.IsOwn ? Translator.T("Da sua conta") : Translator.T("Pública do provedor")));
            SelectedSuggestion = Suggestions.FirstOrDefault(o => o.Value == Value);
            OptionsMessage = problem ?? "";
            OnPropertyChanged(nameof(HasSuggestions));
        }
        finally
        {
            IsLoadingOptions = false;
        }
    }

    public CloudEndpointParameter Parameter { get; }

    public string Name => Parameter.Name;

    public string Label => Parameter.Required ? $"{HelpTitle} *" : HelpTitle;

    /// <summary>Nome traduzido com o original entre parênteses, mostrado no título da ajuda e no rótulo do campo.</summary>
    public string HelpTitle => NomesDeCampos.For(Parameter.Name);

    public bool IsChoice => Parameter.Type == CloudParameterType.Choice;

    public bool IsBoolean => Parameter.Type == CloudParameterType.Boolean;

    public bool IsAsset => Parameter.Type == CloudParameterType.Asset;

    private static readonly HashSet<string> PromptNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "prompt", "negative_prompt", "positivePrompt", "negativePrompt", "system", "text", "instructions", "instruction",
    };

    /// <summary>Campo onde o usuário escreve um prompt (positivo, negativo ou de sistema) ou um texto longo: caixa de 5 linhas.</summary>
    public bool IsMultiline => Parameter.Type == CloudParameterType.Text && (PromptNames.Contains(Parameter.Name) || Parameter.MaxLength is >= 500);

    public bool IsSingleLineText => Parameter.Type == CloudParameterType.Text && !IsMultiline;

    public bool IsNumeric => Parameter.Type is CloudParameterType.Integer or CloudParameterType.Number;

    private bool IsInteger => Parameter.Type == CloudParameterType.Integer;

    /// <summary>Limites do campo numérico: os do catálogo; sem limite declarado, só valores não negativos e um teto largo.</summary>
    public decimal NumMin => Parameter.Min ?? 0m;

    public decimal NumMax => Parameter.Max ?? (IsInteger ? 2_000_000_000m : 100_000m);

    public decimal NumStep => IsInteger ? 1m : (NumMax - NumMin <= 20m ? 0.1m : 1m);

    public string NumFormat => IsInteger ? "0" : "0.##";

    /// <summary>
    /// Valor do campo numérico (nulo = vazio). O controle só aceita números dentro dos limites; inteiros são arredondados. Escrever
    /// aqui grava o texto no <see cref="Value"/>, que segue sendo o que o esquema valida e o adaptador envia.
    /// </summary>
    public decimal? NumberValue
    {
        get => decimal.TryParse(Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : null;
        set
        {
            var text = value is null ? "" : (IsInteger ? Math.Round(Math.Clamp(value.Value, NumMin, NumMax)) : Math.Clamp(value.Value, NumMin, NumMax)).ToString(CultureInfo.InvariantCulture);
            if (text != Value) Value = text;
        }
    }

    /// <summary>Ajuda do campo (do catálogo); o botão "?" mostra ou esconde o texto.</summary>
    public string HelpText => string.IsNullOrWhiteSpace(Parameter.Help) ? "" : Translator.T(Parameter.Help);

    public bool HasHelp => !string.IsNullOrWhiteSpace(Parameter.Help);

    [ObservableProperty]
    public partial bool ShowHelp { get; set; }

    [RelayCommand]
    private void ToggleHelp() => ShowHelp = !ShowHelp;

    /// <summary>Nomes (sem a pasta) dos arquivos escolhidos neste campo, ou o aviso de que não há nenhum.</summary>
    public string FilesText => string.IsNullOrWhiteSpace(Value)
        ? "Nenhum arquivo escolhido"
        : string.Join(", ", EntradasDeArquivo.Paths(Value).Select(Path.GetFileName));

    public bool HasFiles => !string.IsNullOrWhiteSpace(Value);

    public bool CanPickMore => !HasFiles || EntradasDeArquivo.Paths(Value).Count < Math.Max(1, Parameter.MaxItems);

    [RelayCommand]
    private void PickFiles()
    {
        if (_picker is null) return;
        Apply(_picker());
    }

    private void Apply(IReadOnlyList<string> chosen)
    {
        if (chosen.Count == 0) return;
        var max = Math.Max(1, Parameter.MaxItems);
        // Campo de um arquivo só: a nova escolha substitui a anterior. Campo de lista: acrescenta, sem repetir, até o limite.
        var all = max == 1 ? chosen.Take(1).ToList() : EntradasDeArquivo.Paths(Value).Concat(chosen).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        Value = string.Join('\n', all.Take(max));
        Error = all.Count > max ? $"Só cabem {max} arquivos neste campo; os demais foram ignorados." : "";
    }

    [RelayCommand]
    private void ClearFiles()
    {
        Value = "";
        Error = "";
    }

    partial void OnValueChanged(string value)
    {
        OnPropertyChanged(nameof(NumberValue));
        OnPropertyChanged(nameof(FilesText));
        OnPropertyChanged(nameof(HasFiles));
        OnPropertyChanged(nameof(CanPickMore));
    }

    public IReadOnlyList<string> Choices => Parameter.Choices;

    /// <summary>Opções da lista, cada uma com a explicação da sua finalidade (<see cref="ExplicacaoDeOpcoes"/>).</summary>
    public IReadOnlyList<OpcaoViewModel> Options => _options ??= Parameter.Choices.Select(c => new OpcaoViewModel(c, ExplicacaoDeOpcoes.For(Parameter.Name, c))).ToList();

    private IReadOnlyList<OpcaoViewModel>? _options;

    public string Hint => Parameter.Type switch
    {
        // -1 é o valor "automático" de alguns modelos (o provedor escolhe): o limite real começa acima dele.
        CloudParameterType.Integer or CloudParameterType.Number when Parameter.Min == -1m && Parameter.Max is not null =>
            Translator.F("{0} (automático) a {1}", "-1", Parameter.Max.Value.ToString(CultureInfo.InvariantCulture)),
        CloudParameterType.Integer or CloudParameterType.Number when Parameter.Min is not null || Parameter.Max is not null =>
            $"{Parameter.Min?.ToString(CultureInfo.InvariantCulture) ?? "…"} a {Parameter.Max?.ToString(CultureInfo.InvariantCulture) ?? "…"}",
        CloudParameterType.Text when Parameter.MaxLength is { } m => $"até {m} caracteres",
        CloudParameterType.Asset => Parameter.MaxItems > 1
            ? $"Até {Parameter.MaxItems} arquivos de {EntradasDeArquivo.Describe(Parameter.AssetKinds)} do computador. Só são enviados depois do seu consentimento."
            : $"Um arquivo de {EntradasDeArquivo.Describe(Parameter.AssetKinds)} do computador. Só é enviado depois do seu consentimento.",
        _ => "",
    };

    [ObservableProperty]
    public partial string Value { get; set; } = "";

    [ObservableProperty]
    public partial string Error { get; set; } = "";

    public bool BoolValue
    {
        get => Value == "true";
        set
        {
            Value = value ? "true" : "false";
            OnPropertyChanged();
        }
    }
}

/// <summary>Opção de uma lista do formulário: o valor enviado ao provedor e a explicação do que ela faz (vazia se não houver).</summary>
public sealed record OpcaoViewModel(string Value, string Description)
{
    public bool HasDescription => Description.Length > 0;
}

/// <summary>Opção que o provedor listou para um campo (por exemplo, uma voz): o valor enviado, o nome mostrado e de onde ela vem ("Da sua conta", "Pública do provedor").</summary>
public sealed record SugestaoViewModel(string Value, string Label, string Origin);

/// <summary>Uma linha do formulário: um campo de texto longo ou de arquivo (linha inteira), ou até três campos curtos lado a lado.</summary>
public sealed record LinhaDeCampos(IReadOnlyList<CampoViewModel> Fields);

/// <summary>
/// Formulário do endpoint montado pelo esquema (<see cref="CloudEndpoint.Parameters"/>) e validado por
/// <see cref="CloudEndpointValidator"/>. Mostra o custo estimado antes do botão.
/// </summary>
public sealed partial class FormularioEndpointViewModel : ObservableObject
{
    private readonly AcessoViewModel _access;
    private readonly CentralDeIaServico _servico;

    public FormularioEndpointViewModel(AcessoViewModel access, CentralDeIaServico servico)
    {
        _access = access;
        _servico = servico;
        Fields = [.. access.Info.Endpoint!.Parameters.Select(p0 => servico.AdjustParameter(access.Info.Provider.Id, p0)).Select(p => new CampoViewModel(p,
            p.Type == CloudParameterType.Asset ? () => servico.PickAssetFiles(p) : null,
            p.Type == CloudParameterType.Asset ? () => servico.ProjectMediaFor(p) : null,
            servico.HasFieldOptions(access.Info.Provider.Id, p.Name) ? () => servico.LoadFieldOptionsAsync(access.Info.Provider.Id, p.Name) : null))];
        ApplyPreferredValues(access.Info.Model.Categories);
        foreach (var f in Fields) f.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(CampoViewModel.Value)) UpdateEstimate(); };
        UpdateEstimate();
        access.PropertyChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(BlockedReason));
            OnPropertyChanged(nameof(CanSubmit));
        };
    }

    /// <summary>
    /// Valores iniciais preferidos: <c>seed</c> sorteado entre 1 e 10 e <c>output_format</c> (ou <c>outputFormat</c>) em png (modelo de imagem) ou mp4 (modelo de
    /// vídeo), quando o campo existe e a opção é aceita pelo endpoint. O usuário continua podendo mudar.
    /// </summary>
    private void ApplyPreferredValues(IReadOnlyList<string> categories)
    {
        var preferred = ModalityOf(categories) switch { "image" => "png", "video" => "mp4", _ => null };
        foreach (var f in Fields)
        {
            if (f.Parameter.Type == CloudParameterType.Integer && string.Equals(f.Name, "seed", StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrEmpty(f.Value) && (f.Parameter.Max is null || f.Parameter.Max >= 1) && (f.Parameter.Min is null || f.Parameter.Min <= 10))
                f.Value = Random.Shared.Next(1, 11).ToString(CultureInfo.InvariantCulture);
            else if (preferred is not null && f.IsChoice && string.Equals(f.Name.Replace("_", ""), "outputformat", StringComparison.OrdinalIgnoreCase)
                && f.Choices.FirstOrDefault(c => string.Equals(c, preferred, StringComparison.OrdinalIgnoreCase)) is { } choice)
                f.Value = choice;
        }
    }

    public IReadOnlyList<CampoViewModel> Fields { get; }

    /// <summary>Quantos campos curtos cabem lado a lado (3 na Central; 1 num painel estreito, como o da aba IA do editor).</summary>
    public int FieldsPerRow { get; init; } = 3;

    /// <summary>Os campos em linhas: campos curtos seguidos (texto de uma linha, lista, número, sim/não) ficam até <see cref="FieldsPerRow"/> por linha; texto longo e arquivos ocupam a linha inteira.</summary>
    public IReadOnlyList<LinhaDeCampos> Rows => RowsOf(Fields, FieldsPerRow);

    public static IReadOnlyList<LinhaDeCampos> RowsOf(IReadOnlyList<CampoViewModel> fields, int perRow = 3)
    {
        static bool Short(CampoViewModel f) => !f.IsMultiline && !f.IsAsset;
        var rows = new List<LinhaDeCampos>();
        var group = new List<CampoViewModel>();
        void Flush()
        {
            if (group.Count > 0) rows.Add(new LinhaDeCampos([.. group]));
            group.Clear();
        }
        foreach (var f in fields)
        {
            if (!Short(f) || perRow <= 1)
            {
                Flush();
                rows.Add(new LinhaDeCampos([f]));
                continue;
            }
            group.Add(f);
            if (group.Count == perRow) Flush();
        }
        Flush();
        return rows;
    }

    /// <summary>O que o modelo gera ("image", "video", "audio" ou "text"), pelas categorias do catálogo; nulo se não der para saber.</summary>
    public static string? ModalityOf(IReadOnlyList<string> categories)
    {
        static bool Has(IReadOnlyList<string> list, params string[] words) =>
            list.Any(c => words.Any(w => CultureInfo.InvariantCulture.CompareInfo.IndexOf(c, w, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0));
        if (Has(categories, "image", "imagem")) return "image";
        if (Has(categories, "video")) return "video";
        if (Has(categories, "audio", "voz")) return "audio";
        if (Has(categories, "language", "texto")) return "text";
        return null;
    }

    /// <summary>Texto do botão de envio, conforme o que o modelo gera: "Gerar vídeo", "Gerar imagem", "Gerar áudio" ou "Gerar texto".</summary>
    public string SubmitText => ModalityOf(_access.Info.Model.Categories) switch
    {
        "image" => Translator.T("Gerar imagem"),
        "video" => Translator.T("Gerar vídeo"),
        "audio" => Translator.T("Gerar áudio"),
        "text" => Translator.T("Gerar texto"),
        _ => Translator.T("Enviar ao provedor…"),
    };

    public OrigemSelo Badge => _access.Badge;

    public string BlockedReason => _access.BlockedReason;

    public bool CanSubmit => _access.CanUse;

    [ObservableProperty]
    public partial string EstimateText { get; set; } = "";

    [ObservableProperty]
    public partial string ResultMessage { get; set; } = "";

    [ObservableProperty]
    public partial EnvioResultado? Result { get; set; }

    /// <summary>Tarefa criada pelo último envio (nula se nada foi enviado); quem acompanha o resultado observa esta propriedade.</summary>
    [ObservableProperty]
    public partial AiJobRecord? LastJob { get; set; }

    [ObservableProperty]
    public partial string Errors { get; set; } = "";

    public IReadOnlyDictionary<string, string> Values =>
        Fields.Where(f => !string.IsNullOrWhiteSpace(f.Value)).ToDictionary(f => f.Name, f => f.Value, StringComparer.Ordinal);

    /// <summary>Valida pelo esquema do endpoint e marca cada campo com o seu erro.</summary>
    public bool Validate()
    {
        var errors = CloudEndpointValidator.Validate(_access.Info.Endpoint!, Values).Select(e => Translator.T(e)).ToList(); // as regras do catálogo vêm em pt-BR e têm tradução
        foreach (var f in Fields) f.Error = string.Join(" ", errors.Where(e => e.Contains($"'{f.Name}'", StringComparison.Ordinal)));
        Errors = string.Join(Environment.NewLine, errors.Where(e => Fields.All(f => !e.Contains($"'{f.Name}'", StringComparison.Ordinal))));
        return errors.Count == 0;
    }

    private void UpdateEstimate()
    {
        var estimate = CentralDeIaServico.EstimateFor(_access.Info, Values);
        EstimateText = estimate.Expected is null
            ? "Custo estimado: desconhecido."
            : $"Custo estimado: {CentralDeIaTexto.Money(estimate.Expected.Value, estimate.Currency)} (até {CentralDeIaTexto.Money(estimate.Maximum!.Value, estimate.Currency)}). A cobrança vem do provedor.";
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (!Validate())
        {
            Result = EnvioResultado.Invalido;
            ResultMessage = "Corrija os campos destacados.";
            return;
        }
        var response = await _servico.SendAsync(_access.Info, Values, $"Gerar com {_access.Info.Model.Name}");
        Result = response.Resultado;
        ResultMessage = response.Mensagem;
        if (response.Job is { } job && response.Resultado is EnvioResultado.Enviado or EnvioResultado.Incerto) LastJob = job;
        OnPropertyChanged(nameof(BlockedReason));
        OnPropertyChanged(nameof(CanSubmit));
    }
}
