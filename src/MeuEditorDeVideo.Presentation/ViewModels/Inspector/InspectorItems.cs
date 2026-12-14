// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using MeuEditorDeVideo.Presentation.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

public sealed record Option<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>Editor do clipe dono dos itens do inspetor (vídeo ou áudio).</summary>
public interface IClipEditor
{
    void UpdateClip(Func<Clip, Clip> change, string description, string? mergeKey = null);
    MediaTime Offset(Clip clip);
    void UpdateEffect(Guid effectId, Func<EffectInstance, EffectInstance> change, string description, string? mergeKey);
    void RemoveEffect(Guid effectId);
    void MoveEffect(Guid effectId, int direction);
    void ChooseLut(EffectItemViewModel item);

    /// <summary>Nome da mídia de um recurso (Id), quando o efeito usa uma mídia da biblioteca.</summary>
    string? MediaName(string? id) => null;

    // Animação (keyframes) dos parâmetros de efeito, no instante do cursor. Editores sem efeitos animáveis ignoram.

    /// <summary>Cria/atualiza o keyframe do parâmetro no cursor. <paramref name="onlyIfAnimated"/>: sem animação, altera o valor fixo.</summary>
    void SetEffectKeyframe(Guid effectId, string key, double value, bool onlyIfAnimated) { }

    /// <summary>Remove o keyframe do parâmetro no cursor.</summary>
    void RemoveEffectKeyframe(Guid effectId, string key) { }

    /// <summary>Remove toda a animação do parâmetro.</summary>
    void ClearEffectAnimation(Guid effectId, string key) { }

    /// <summary>Move o cursor ao keyframe anterior/seguinte do parâmetro.</summary>
    void GoToEffectKeyframe(Guid effectId, string key, bool forward) { }
}

/// <summary>Valor numérico exibido num controle deslizante; evita reenvio ao atualizar a partir do modelo.</summary>
public abstract partial class ValueItemViewModel : ObservableObject
{
    /// <summary>Texto lido por leitores de tela (itens de lista usam o texto do objeto).</summary>
    public override string ToString() => Label;

    private bool _updating;

    protected ValueItemViewModel(string label, double min, double max, string unit, double step)
    {
        Label = label;
        Min = min;
        Max = max;
        Unit = unit;
        Step = step;
    }

    public string Label { get; }
    public double Min { get; }
    public double Max { get; }
    public string Unit { get; }
    public double Step { get; }

    [ObservableProperty]
    public partial double Value { get; set; }

    public string Display => Value.ToString(Step < 1 ? "0.##" : "0", CultureInfo.GetCultureInfo("pt-BR")) + Unit;

    partial void OnValueChanged(double value)
    {
        OnPropertyChanged(nameof(Display));
        if (!_updating) Commit(Math.Clamp(value, Min, Max));
    }

    protected abstract void Commit(double value);

    /// <summary>Atualiza a partir do modelo sem gerar comando.</summary>
    public void Load(double value)
    {
        _updating = true;
        try
        {
            if (Math.Abs(Value - value) > 1e-9) Value = value;
        }
        finally
        {
            _updating = false;
        }
    }

    /// <summary>Volta ao padrão (duplo clique no controle).</summary>
    [RelayCommand]
    protected virtual void Reset() { }
}

/// <summary>Propriedade animável por keyframes (posição, escala, rotação, opacidade — RF144–RF148).</summary>
public sealed partial class AnimatedValueViewModel(IClipEditor owner, string property, string label, double min, double max,
    string unit, double factor, double defaultValue, double step = 1)
    : ValueItemViewModel(label, min, max, unit, step)
{
    public string Property { get; } = property;

    /// <summary>A propriedade tem keyframes.</summary>
    [ObservableProperty]
    public partial bool IsAnimated { get; set; }

    /// <summary>Há keyframe no instante do cursor.</summary>
    [ObservableProperty]
    public partial bool HasKeyHere { get; set; }

    public string KeyToolTip => HasKeyHere ? $"Remover keyframe de {Label.ToLowerInvariant()} neste instante" : $"Adicionar keyframe de {Label.ToLowerInvariant()} neste instante";

    partial void OnHasKeyHereChanged(bool value) => OnPropertyChanged(nameof(KeyToolTip));

    protected override void Commit(double value) =>
        owner.UpdateClip(c => ClipAnimation.SetValue(c, Property, owner.Offset(c), value / factor), $"Ajustar {Label.ToLowerInvariant()}", Property);

    protected override void Reset() => Value = defaultValue * factor;

    [RelayCommand]
    private void ToggleKey() =>
        owner.UpdateClip(c => ClipAnimation.ToggleKeyframe(c, Property, owner.Offset(c)), HasKeyHere ? "Remover keyframe" : "Adicionar keyframe");

    [RelayCommand]
    private void ClearKeys() =>
        owner.UpdateClip(c => ClipAnimation.ClearKeyframes(c, Property, owner.Offset(c)), $"Remover animação de {Label.ToLowerInvariant()}");

    public void Refresh(Clip clip, MediaTime offset)
    {
        Load(ClipAnimation.ValueAt(clip, Property, offset) * factor);
        IsAnimated = ClipAnimation.IsAnimated(clip, Property);
        HasKeyHere = ClipAnimation.HasKeyframeAt(clip, Property, offset);
    }
}

/// <summary>Propriedade simples do clipe (recorte, entrada/saída gradual).</summary>
public sealed partial class ClipValueViewModel(IClipEditor owner, string key, string label, double min, double max, string unit,
    Func<Clip, double> get, Func<Clip, double, Clip> set, double defaultValue = 0, double step = 1)
    : ValueItemViewModel(label, min, max, unit, step)
{
    protected override void Commit(double value) => owner.UpdateClip(c => set(c, value), $"Ajustar {Label.ToLowerInvariant()}", key);

    protected override void Reset() => Value = defaultValue;

    public void Refresh(Clip clip) => Load(get(clip));
}

/// <summary>Efeito na pilha do clipe (RF086–RF089).</summary>
public sealed partial class EffectItemViewModel : ObservableObject
{
    /// <summary>Texto lido por leitores de tela (itens de lista usam o texto do objeto).</summary>
    public override string ToString() => Name;

    private readonly IClipEditor _owner;
    private bool _updating;

    public EffectItemViewModel(IClipEditor owner, EffectInstance effect, MediaTime offset = default)
    {
        _owner = owner;
        Effect = effect;
        Definition = EffectCatalog.Find(effect.Type)!;
        foreach (var p in Definition.Parameters)
        {
            EffectParameterViewModel vm = p.Kind switch
            {
                ParameterKind.Slider => new SliderParameterViewModel(this, p),
                ParameterKind.Choice => new ChoiceParameterViewModel(this, p),
                ParameterKind.Color => new ColorParameterViewModel(this, p),
                ParameterKind.Curve => new CurveParameterViewModel(this, p),
                _ => new WheelParameterViewModel(this, p),
            };
            Parameters.Add(vm);
        }
        Load(effect, offset);
    }

    public EffectInstance Effect { get; private set; }
    public EffectDefinition Definition { get; }
    public Guid Id => Effect.Id;
    public string Name => Definition.Name;
    public string Description => Definition.Description;
    public bool UsesResource => Definition.UsesResource;
    public string ResourceName => string.IsNullOrEmpty(Effect.Resource) ? "Nenhum arquivo escolhido"
        : Effect.Type == EffectCatalog.AudioVisualizer ? (_owner.MediaName(Effect.Resource) ?? "Mídia removida")
        : Path.GetFileName(Effect.Resource);
    public ObservableCollection<EffectParameterViewModel> Parameters { get; } = [];

    /// <summary>Acessórios no rosto: galeria com miniaturas (null nos demais efeitos).</summary>
    public IReadOnlyList<AccessoryChoice>? AccessoryChoices => Effect.Type == EffectCatalog.Accessory ? AccessoryGallery.Choices : null;

    public bool IsAccessory => Effect.Type == EffectCatalog.Accessory;

    /// <summary>Índice do acessório escolhido na galeria (espelha o parâmetro "accessory").</summary>
    [ObservableProperty]
    public partial int AccessoryIndex { get; set; }

    partial void OnAccessoryIndexChanged(int value)
    {
        if (!_updating && value >= 0 && IsAccessory)
            Update(e => EffectCatalog.WithValue(e, "accessory", value), $"Acessório: {AccessoryCatalog.FromIndex(value).Name}", null);
    }

    /// <summary>Curvas: um único editor com seletor de canal.</summary>
    public bool IsCurves => Effect.Type == EffectCatalog.Curves;

    [ObservableProperty]
    public partial bool Enabled { get; set; }

    [ObservableProperty]
    public partial bool IsExpanded { get; set; } = true;

    partial void OnEnabledChanged(bool value)
    {
        if (!_updating) Update(e => e with { Enabled = value }, value ? $"Ativar {Name}" : $"Desativar {Name}", null);
    }

    /// <param name="offset">Instante do cursor relativo ao início do clipe (valores e keyframes animados são lidos nele).</param>
    public void Load(EffectInstance effect, MediaTime offset = default)
    {
        Effect = effect;
        _updating = true;
        try
        {
            Enabled = effect.Enabled;
            foreach (var p in Parameters) p.Load(effect, offset);
            if (IsAccessory) AccessoryIndex = (int)Math.Round(EffectCatalog.Value(effect, "accessory"));
        }
        finally
        {
            _updating = false;
        }
        OnPropertyChanged(nameof(ResourceName));
    }

    public void Update(Func<EffectInstance, EffectInstance> change, string description, string? mergeKey) =>
        _owner.UpdateEffect(Id, change, description, mergeKey is null ? null : $"{Id}:{mergeKey}");

    [RelayCommand] private void Remove() => _owner.RemoveEffect(Id);
    [RelayCommand] private void MoveUp() => _owner.MoveEffect(Id, -1);
    [RelayCommand] private void MoveDown() => _owner.MoveEffect(Id, +1);
    [RelayCommand] private void Reset() => Update(e => e with { Parameters = e.Parameters.Clear(), Keyframes = e.Keyframes.Clear() }, $"Redefinir {Name}", null);

    public void SetKeyframe(string key, double value, bool onlyIfAnimated) => _owner.SetEffectKeyframe(Id, key, value, onlyIfAnimated);
    public void RemoveKeyframe(string key) => _owner.RemoveEffectKeyframe(Id, key);
    public void ClearAnimation(string key) => _owner.ClearEffectAnimation(Id, key);
    public void GoToKeyframe(string key, bool forward) => _owner.GoToEffectKeyframe(Id, key, forward);
    [RelayCommand] private void ChooseResource() => _owner.ChooseLut(this);
}

public abstract partial class EffectParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : ObservableObject
{
    /// <summary>Texto lido por leitores de tela (itens de lista usam o texto do objeto).</summary>
    public override string ToString() => Label;

    protected bool Updating;

    public EffectItemViewModel Owner { get; } = owner;
    public EffectParameter Parameter { get; } = parameter;
    public string Label => Parameter.Label;

    public void Load(EffectInstance effect, MediaTime offset = default)
    {
        Updating = true;
        try
        {
            OnLoadAt(effect, offset);
        }
        finally
        {
            Updating = false;
        }
    }

    protected abstract void OnLoad(EffectInstance effect);

    /// <summary>Carrega no instante do cursor (relativo ao clipe); só os parâmetros animáveis usam o instante.</summary>
    protected virtual void OnLoadAt(EffectInstance effect, MediaTime offset) => OnLoad(effect);
}

public sealed partial class SliderParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : EffectParameterViewModel(owner, parameter)
{
    public double Min => Parameter.Min;
    public double Max => Parameter.Max;
    public double Step => Parameter.Max - Parameter.Min <= 10 ? 0.05 : 1;

    [ObservableProperty]
    public partial double Value { get; set; }

    public string Display => Value.ToString(Step < 1 ? "0.##" : "0", CultureInfo.GetCultureInfo("pt-BR")) + Parameter.Unit;

    /// <summary>O parâmetro pode ter keyframes (efeitos visuais; controles contínuos).</summary>
    public bool CanAnimate => EffectAnimation.IsAnimatable(Owner.Definition.Type, Parameter.Key);

    /// <summary>O parâmetro tem keyframes.</summary>
    [ObservableProperty]
    public partial bool IsAnimated { get; set; }

    /// <summary>Há keyframe no instante do cursor.</summary>
    [ObservableProperty]
    public partial bool HasKeyHere { get; set; }

    public string KeyToolTip => HasKeyHere ? $"Remover keyframe de {Label.ToLowerInvariant()} neste instante" : $"Adicionar keyframe de {Label.ToLowerInvariant()} neste instante";
    public string PreviousKeyToolTip => $"Ir ao keyframe anterior de {Label.ToLowerInvariant()}";
    public string NextKeyToolTip => $"Ir ao keyframe seguinte de {Label.ToLowerInvariant()}";
    public string ClearKeysToolTip => $"Remover a animação de {Label.ToLowerInvariant()}";

    partial void OnHasKeyHereChanged(bool value) => OnPropertyChanged(nameof(KeyToolTip));

    partial void OnValueChanged(double value)
    {
        OnPropertyChanged(nameof(Display));
        if (Updating) return;
        if (IsAnimated) Owner.SetKeyframe(Parameter.Key, value, onlyIfAnimated: true);
        else Owner.Update(e => EffectCatalog.WithValue(e, Parameter.Key, value), $"Ajustar {Owner.Name}: {Label.ToLowerInvariant()}", Parameter.Key);
    }

    [RelayCommand]
    private void Reset() => Value = Parameter.Default;

    /// <summary>Sem keyframe no cursor, cria um com o valor mostrado (o primeiro liga a animação); com keyframe, remove-o.</summary>
    [RelayCommand]
    private void ToggleKey()
    {
        if (HasKeyHere) Owner.RemoveKeyframe(Parameter.Key);
        else Owner.SetKeyframe(Parameter.Key, Value, onlyIfAnimated: false);
    }

    [RelayCommand] private void PreviousKey() => Owner.GoToKeyframe(Parameter.Key, forward: false);
    [RelayCommand] private void NextKey() => Owner.GoToKeyframe(Parameter.Key, forward: true);
    [RelayCommand] private void ClearKeys() => Owner.ClearAnimation(Parameter.Key);

    protected override void OnLoad(EffectInstance effect) => OnLoadAt(effect, MediaTime.Zero);

    protected override void OnLoadAt(EffectInstance effect, MediaTime offset)
    {
        Value = EffectAnimation.ValueAt(effect, Parameter.Key, offset);
        IsAnimated = EffectAnimation.IsAnimated(effect, Parameter.Key);
        HasKeyHere = EffectAnimation.HasKeyframeAt(effect, Parameter.Key, offset);
    }
}

public sealed partial class ChoiceParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : EffectParameterViewModel(owner, parameter)
{
    public IReadOnlyList<string> Options => Parameter.Options ?? [];

    [ObservableProperty]
    public partial int SelectedIndex { get; set; }

    partial void OnSelectedIndexChanged(int value)
    {
        if (!Updating && value >= 0) Owner.Update(e => EffectCatalog.WithValue(e, Parameter.Key, value), $"{Owner.Name}: {Label.ToLowerInvariant()}", null);
    }

    protected override void OnLoad(EffectInstance effect) => SelectedIndex = (int)Math.Round(EffectCatalog.Value(effect, Parameter.Key));
}

/// <summary>Cor em hexadecimal (#RRGGBB) com amostra.</summary>
public sealed partial class ColorParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : EffectParameterViewModel(owner, parameter)
{
    [ObservableProperty]
    public partial string Hex { get; set; } = "#000000";

    /// <summary>Amostra da cor ("#AARRGGBB", vira pincel na view).</summary>
    [ObservableProperty]
    public partial string Swatch { get; set; } = "#FF000000";

    partial void OnHexChanged(string value)
    {
        if (!TryParse(value, out var r, out var g, out var b)) return;
        Swatch = ArgbColor.FromRgb(r, g, b).ToArgbHex();
        if (!Updating) Owner.Update(e => EffectCatalog.WithColor(e, Parameter.Key, r / 255.0, g / 255.0, b / 255.0), $"{Owner.Name}: {Label.ToLowerInvariant()}", Parameter.Key);
    }

    /// <summary>Cores rápidas (verde e azul de estúdio, branco, cinza neutro).</summary>
    public IReadOnlyList<string> Presets { get; } = ["#00B140", "#0047BB", "#FFFFFF", "#808080", "#000000"];

    [RelayCommand]
    private void UsePreset(string hex) => Hex = hex;

    protected override void OnLoad(EffectInstance effect)
    {
        var (r, g, b) = EffectCatalog.ColorValue(effect, Parameter.Key);
        Hex = $"#{(byte)Math.Round(r * 255):X2}{(byte)Math.Round(g * 255):X2}{(byte)Math.Round(b * 255):X2}";
    }

    public static bool TryParse(string? text, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        var t = (text ?? "").Trim().TrimStart('#');
        if (t.Length != 6 || !int.TryParse(t, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v)) return false;
        r = (byte)(v >> 16);
        g = (byte)(v >> 8);
        b = (byte)v;
        return true;
    }
}

/// <summary>Curva de tons de um canal; o editor gráfico lê e grava os pontos.</summary>
public sealed partial class CurveParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : EffectParameterViewModel(owner, parameter)
{
    [ObservableProperty]
    public partial IReadOnlyList<(double X, double Y)> Points { get; set; } = [(0, 0), (1, 1)];

    public ArgbColor Stroke => Parameter.Key switch
    {
        "r" => ArgbColor.FromRgb(0xF0, 0x52, 0x5F),
        "g" => ArgbColor.FromRgb(0x2E, 0xC2, 0x6B),
        "b" => ArgbColor.FromRgb(0x3D, 0x8E, 0xFF),
        _ => ArgbColor.FromRgb(0xE8, 0xED, 0xF7),
    };

    /// <summary>Chamado pelo editor de curva durante o arraste.</summary>
    public void SetPoints(IReadOnlyList<(double X, double Y)> points)
    {
        Points = points;
        Owner.Update(e => EffectCatalog.WithCurve(e, Parameter.Key, points), $"Curvas: {Label.ToLowerInvariant()}", "curve." + Parameter.Key);
    }

    [RelayCommand]
    private void Reset() => SetPoints([(0, 0), (1, 1)]);

    protected override void OnLoad(EffectInstance effect) => Points = EffectCatalog.CurvePoints(effect, Parameter.Key);
}

/// <summary>Roda de cor (sombras, tons médios, realces) com luminância.</summary>
public sealed partial class WheelParameterViewModel(EffectItemViewModel owner, EffectParameter parameter) : EffectParameterViewModel(owner, parameter)
{
    [ObservableProperty]
    public partial double X { get; set; }

    [ObservableProperty]
    public partial double Y { get; set; }

    [ObservableProperty]
    public partial double Luminance { get; set; }

    partial void OnXChanged(double value) => Push();
    partial void OnYChanged(double value) => Push();
    partial void OnLuminanceChanged(double value) => Push();

    private void Push()
    {
        if (Updating) return;
        double x = X, y = Y, l = Luminance;
        Owner.Update(e => EffectCatalog.WithWheel(e, Parameter.Key, x, y, l), $"Rodas de cor: {Label.ToLowerInvariant()}", "wheel." + Parameter.Key);
    }

    [RelayCommand]
    private void Reset()
    {
        Updating = true;
        X = 0;
        Y = 0;
        Updating = false;
        Luminance = 0;
        Push();
    }

    protected override void OnLoad(EffectInstance effect)
    {
        var (x, y, l) = EffectCatalog.WheelValue(effect, Parameter.Key);
        X = x;
        Y = y;
        Luminance = l;
    }
}

/// <summary>Item da biblioteca de efeitos/cor/transições (painel A).</summary>
public sealed record LibraryEffectItem(string Key, string Name, string Description, string Glyph)
{
    // Os nomes vêm do catálogo em pt-BR (código), fora da árvore WPF que o LocalizationHook traduz.
    public string Name { get; init; } = Localization.Translator.T(Name);

    public string Description { get; init; } = Localization.Translator.T(Description);

    /// <summary>Categoria da biblioteca de efeitos (pt-BR, chave de filtro); vazia nas outras seções.</summary>
    public string Category { get; init; } = "";

    /// <summary>Mostra a miniatura do efeito (<see cref="Media.EffectPreviews"/>) na lista.</summary>
    public bool HasPreview { get; init; }

    /// <summary>Nome lido por leitores de tela (o item da lista usa o texto do objeto).</summary>
    public override string ToString() => Name;
}
