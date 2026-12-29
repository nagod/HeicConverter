using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HeicConverter.Models;

namespace HeicConverter.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ConvertViewModel _convertViewModel;
    private readonly ImportViewModel _importViewModel;

    [ObservableProperty] private object currentView;
    [ObservableProperty] private bool isImportView = true;

    public MainViewModel(
        ImportViewModel importViewModel,
        ConvertViewModel convertViewModel)
    {
        _importViewModel = importViewModel;
        _convertViewModel = convertViewModel;

        currentView = _importViewModel;

        _importViewModel.RequestStartConversion += OnStartConversionRequested;
        _convertViewModel.RequestBackToImport += ShowImport;

        _importViewModel.ImageFiles.CollectionChanged +=
            (_, _) => OnPropertyChanged(nameof(HasFiles));
    }

    public bool HasFiles => _importViewModel.ImageFiles.Count > 0;

    private async void OnStartConversionRequested()
    {
        await StartConversion();
    }


    [RelayCommand]
    private async Task StartConversion()
    {
        List<ImageFile> selectedFiles = _importViewModel.ImageFiles.ToList();

        if (_importViewModel.ImageFiles.Count == 0)
            return;

        IsImportView = false;
        CurrentView = _convertViewModel;

        await _convertViewModel.ConvertFilesAsync(selectedFiles);
    }

    [RelayCommand]
    private void ShowImport()
    {
        IsImportView = true;
        CurrentView = _importViewModel;
    }
}