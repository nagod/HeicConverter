using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using HeicConverter.Models;

namespace HeicConverter.ViewModels;

public partial class ImportViewModel : ViewModelBase
{
    public ImportViewModel()
    {
        ImageFiles.CollectionChanged += OnImageFilesChanged;
        SelectedImageFiles.CollectionChanged += (_, _) =>
            OnPropertyChanged(nameof(HasSelectedFiles));
    }

    public ObservableCollection<ImageFile> ImageFiles { get; } = [];

    public ObservableCollection<ImageFile> SelectedImageFiles { get; } = [];

    public int ImageFilesCount => ImageFiles.Count;

    public bool HasFiles => ImageFiles.Count > 0;

    public bool HasSelectedFiles => SelectedImageFiles.Count > 0;
    public bool HasNoFiles => ImageFiles.Count == 0;

    public event Action RequestStartConversion;

    private void OnImageFilesChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(ImageFilesCount));
        OnPropertyChanged(nameof(HasFiles));
        OnPropertyChanged(nameof(HasNoFiles));
    }


    [RelayCommand]
    private void AddFiles(List<string> filePaths)
    {
        foreach (string filePath in filePaths)
        {
            string extension = Path.GetExtension(filePath);

            if (!extension.Contains(".heic", StringComparison.OrdinalIgnoreCase) &&
                !extension.Contains(".heif", StringComparison.OrdinalIgnoreCase)) continue;

            ImageFiles.Add(new ImageFile(filePath));
        }
    }

    [RelayCommand]
    private void RemoveSelectedFiles()
    {
        foreach (ImageFile imageFile in SelectedImageFiles.ToList()) ImageFiles.Remove(imageFile);
        SelectedImageFiles.Clear();
    }

    [RelayCommand]
    private void StartConversion()
    {
        if (!HasSelectedFiles)
            return;

        RequestStartConversion?.Invoke();
    }
}