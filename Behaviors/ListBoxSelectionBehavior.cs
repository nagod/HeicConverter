using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;
using HeicConverter.Models;

namespace HeicConverter.Behaviors;

public class ListBoxSelectionBehavior : Behavior<ListBox>
{
    public static readonly StyledProperty<ObservableCollection<ImageFile>> SelectedItemsProperty =
        AvaloniaProperty.Register<ListBoxSelectionBehavior, ObservableCollection<ImageFile>>(
            nameof(SelectedItems));

    public ObservableCollection<ImageFile> SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject!.SelectionChanged += OnSelectionChanged;
    }

    protected override void OnDetaching()
    {
        AssociatedObject!.SelectionChanged -= OnSelectionChanged;

        base.OnDetaching();
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SelectedItems is null)
            return;

        foreach (ImageFile file in e.AddedItems)
            if (!SelectedItems.Contains(file))
                SelectedItems.Add(file);

        foreach (ImageFile file in e.RemovedItems) SelectedItems.Remove(file);
    }
}