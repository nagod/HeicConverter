using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.Xaml.Interactivity;

namespace HeicConverter.Behaviors;

public class DragAndDropBehavior : Behavior<Border>
{
    public static readonly StyledProperty<ICommand> DropCommandProperty =
        AvaloniaProperty.Register<DragAndDropBehavior, ICommand>(
            nameof(DropCommand));

    public ICommand DropCommand
    {
        get => GetValue(DropCommandProperty);
        set => SetValue(DropCommandProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject?.AddHandler(DragDrop.DragEnterEvent, OnDragEnter);
        AssociatedObject?.AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AssociatedObject?.AddHandler(DragDrop.DragLeaveEvent, OnDragLeave);
        AssociatedObject?.AddHandler(DragDrop.DropEvent, OnDrop);
    }

    protected override void OnDetaching()
    {
        AssociatedObject?.RemoveHandler(DragDrop.DragOverEvent, OnDragOver);
        AssociatedObject?.RemoveHandler(DragDrop.DropEvent, OnDrop);
        AssociatedObject?.RemoveHandler(DragDrop.DragEnterEvent, OnDragEnter);
        AssociatedObject?.RemoveHandler(DragDrop.DragLeaveEvent, OnDragLeave);
        base.OnDetaching();
    }

    private void OnDragEnter(object sender, DragEventArgs e)
    {
        if (AssociatedObject is null) return;

        AssociatedObject.Background = Brushes.LightBlue;
        AssociatedObject.BorderBrush = Brushes.DodgerBlue;
    }

    private void OnDragOver(object sender, DragEventArgs e)
    {
        bool isValidType = e.DataTransfer.Contains(DataFormat.File);
        e.DragEffects = isValidType ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void OnDragLeave(object sender, DragEventArgs e)
    {
        if (AssociatedObject is null)
            return;

        AssociatedObject.Background = Brushes.Transparent;
        AssociatedObject.BorderBrush = Brushes.Aqua;
    }

    private void OnDrop(object sender, DragEventArgs e)
    {
        IStorageItem[] files = e.DataTransfer.TryGetFiles();
        if (files is null || files.Length == 0) return;
        List<string> filePaths = files.Select(file => file.Path.LocalPath).ToList();

        Dispatcher.UIThread.Post(() =>
        {
            ICommand command = GetValue(DropCommandProperty);
            OnDragLeave(sender, e);
            command?.Execute(filePaths);
        });
    }
}