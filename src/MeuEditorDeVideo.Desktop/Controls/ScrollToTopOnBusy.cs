// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace MeuEditorDeVideo.Desktop.Controls;

/// <summary>
/// Painéis de Propriedades: quando uma tarefa é solicitada, rola o painel para o início, onde fica o aviso de andamento.
/// Uso num <see cref="ScrollViewer"/>: <c>ctl:ScrollToTopOnBusy.Enabled="True"</c>. A tarefa é a propriedade <c>IsBusy</c> do
/// contexto passando a verdadeira; com <c>Source</c> (outro objeto) e <c>Property</c> (nome da propriedade), vale a propriedade
/// indicada: booleana (vira verdadeira) ou coleção (ganha um item), como a lista de execuções da IA remota.
/// </summary>
public sealed class ScrollToTopOnBusy : AvaloniaObject
{
    public static readonly AttachedProperty<bool> EnabledProperty =
        AvaloniaProperty.RegisterAttached<ScrollToTopOnBusy, ScrollViewer, bool>("Enabled");

    public static readonly AttachedProperty<object?> SourceProperty =
        AvaloniaProperty.RegisterAttached<ScrollToTopOnBusy, ScrollViewer, object?>("Source");

    public static readonly AttachedProperty<string> PropertyProperty =
        AvaloniaProperty.RegisterAttached<ScrollToTopOnBusy, ScrollViewer, string>("Property", "IsBusy");

    private static readonly AttachedProperty<Watcher?> WatcherProperty =
        AvaloniaProperty.RegisterAttached<ScrollToTopOnBusy, ScrollViewer, Watcher?>("Watcher");

    static ScrollToTopOnBusy()
    {
        EnabledProperty.Changed.AddClassHandler<ScrollViewer>((v, _) => Rewire(v));
        SourceProperty.Changed.AddClassHandler<ScrollViewer>((v, _) => Rewire(v));
        PropertyProperty.Changed.AddClassHandler<ScrollViewer>((v, _) => Rewire(v));
    }

    public static bool GetEnabled(ScrollViewer view) => view.GetValue(EnabledProperty);

    public static void SetEnabled(ScrollViewer view, bool value) => view.SetValue(EnabledProperty, value);

    public static object? GetSource(ScrollViewer view) => view.GetValue(SourceProperty);

    public static void SetSource(ScrollViewer view, object? value) => view.SetValue(SourceProperty, value);

    public static string GetProperty(ScrollViewer view) => view.GetValue(PropertyProperty);

    public static void SetProperty(ScrollViewer view, string value) => view.SetValue(PropertyProperty, value);

    private static void Rewire(ScrollViewer view)
    {
        view.DataContextChanged -= OnDataContextChanged;
        view.GetValue(WatcherProperty)?.Dispose();
        view.SetValue(WatcherProperty, null);
        if (!GetEnabled(view)) return;
        view.DataContextChanged += OnDataContextChanged;
        var source = GetSource(view) ?? view.DataContext;
        if (source is not null) view.SetValue(WatcherProperty, new Watcher(view, source, GetProperty(view)));
    }

    private static void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (sender is ScrollViewer view) Rewire(view);
    }

    private sealed class Watcher : IDisposable
    {
        private readonly ScrollViewer _view;
        private readonly object _source;
        private readonly string _property;
        private INotifyCollectionChanged? _collection;

        public Watcher(ScrollViewer view, object source, string property)
        {
            (_view, _source, _property) = (view, source, property);
            if (source is INotifyPropertyChanged notify) notify.PropertyChanged += OnPropertyChanged;
            Attach();
        }

        private object? Value => _source.GetType().GetProperty(_property)?.GetValue(_source);

        private void Attach()
        {
            if (_collection is not null) _collection.CollectionChanged -= OnCollectionChanged;
            _collection = Value as INotifyCollectionChanged;
            if (_collection is not null) _collection.CollectionChanged += OnCollectionChanged;
        }

        private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != _property) return;
            Attach();
            if (Value is true) ScrollUp();
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add) ScrollUp();
        }

        // Depois do layout: o aviso de andamento só aparece depois da mudança.
        private void ScrollUp() => Dispatcher.UIThread.Post(_view.ScrollToHome, DispatcherPriority.Loaded);

        public void Dispose()
        {
            if (_source is INotifyPropertyChanged notify) notify.PropertyChanged -= OnPropertyChanged;
            if (_collection is not null) _collection.CollectionChanged -= OnCollectionChanged;
        }
    }
}
