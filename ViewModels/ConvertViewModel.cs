using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HeicConverter.Models;
using HeicConverter.Services;

namespace HeicConverter.ViewModels;

public partial class ConvertViewModel : ViewModelBase
{
    private readonly IImageConverter _imageConverter;
    private CancellationTokenSource? _cancellationTokenSource;

    [ObservableProperty] private int completedFiles;

    [ObservableProperty] private string currentFile = string.Empty;

    [ObservableProperty] private bool isConverting;

    [ObservableProperty] private bool isFinished;

    [ObservableProperty] private double progress;

    [ObservableProperty] private string statusMessage = "Vorbereitung ...";

    [ObservableProperty] private int totalFiles;

    [ObservableProperty] private bool wasCancelled;

    public ConvertViewModel(IImageConverter imageConverter)
    {
        _imageConverter = imageConverter;
    }

    public event Action? RequestBackToImport;

    public async Task ConvertFilesAsync(
        IReadOnlyList<ImageFile> files)
    {
        if (files.Count == 0)
            return;

        _cancellationTokenSource = new CancellationTokenSource();

        IsConverting = true;
        IsFinished = false;
        WasCancelled = false;

        CompletedFiles = 0;
        TotalFiles = files.Count;
        Progress = 0;

        StatusMessage = "Konvertierung wird vorbereitet ...";

        const ImageOutputFormat format = ImageOutputFormat.Jpeg;
        const int quality = 90;

        try
        {
            foreach (ImageFile file in files)
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                CurrentFile = file.Name;
                StatusMessage = $"Konvertiere {file.Name} ...";

                string outputPath = CreateOutputPath(
                    file.ImageFilePath,
                    format);

                ConversionResult result = await _imageConverter.ConvertAsync(
                    file.ImageFilePath,
                    outputPath,
                    format,
                    quality,
                    _cancellationTokenSource.Token);

                if (!result.Success)
                    StatusMessage = $"Fehler bei {file.Name}: {result.ErrorMessage}";

                CompletedFiles++;
                Progress = (double)CompletedFiles / TotalFiles * 100;
            }

            StatusMessage = "Konvertierung abgeschlossen.";
            CurrentFile = string.Empty;
        }
        catch (OperationCanceledException)
        {
            WasCancelled = true;
            StatusMessage = "Konvertierung abgebrochen.";
        }
        finally
        {
            IsConverting = false;
            IsFinished = true;

            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    private static string CreateOutputPath(
        string inputPath,
        ImageOutputFormat format)
    {
        string directory = Path.GetDirectoryName(inputPath)
                           ?? throw new InvalidOperationException("Ungültiger Dateipfad.");

        string fileName = Path.GetFileNameWithoutExtension(inputPath);

        string extension = format switch
        {
            ImageOutputFormat.Jpeg => ".jpg",
            ImageOutputFormat.Png => ".png",
            _ => throw new NotSupportedException()
        };

        string outputPath = Path.Combine(
            directory,
            $"{fileName}_converted{extension}");

        int counter = 1;

        while (File.Exists(outputPath))
        {
            outputPath = Path.Combine(
                directory,
                $"{fileName}_converted_{counter}{extension}");

            counter++;
        }

        return outputPath;
    }

    [RelayCommand]
    private void Cancel()
    {
        _cancellationTokenSource?.Cancel();
    }

    [RelayCommand]
    private void BackToImport()
    {
        RequestBackToImport?.Invoke();
    }
}