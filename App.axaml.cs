using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HeicConverter.Services;
using HeicConverter.ViewModels;
using HeicConverter.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HeicConverter;

public class App : Application
{
    private IServiceCollection _serviceCollection;
    private ServiceProvider _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        _serviceCollection = new ServiceCollection();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Services registrieren
        _serviceCollection.AddSingleton<IImageConverter, ImageConverter>();

        // ViewModels registrieren
        _serviceCollection.AddSingleton<ImportViewModel>();
        _serviceCollection.AddSingleton<ConvertViewModel>();
        _serviceCollection.AddSingleton<MainViewModel>();

        // Container erstellen
        _serviceProvider = _serviceCollection.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = _serviceProvider.GetRequiredService<MainViewModel>()
            };
            desktop.Exit += (_, _) => { _serviceProvider.Dispose(); };
        }

        base.OnFrameworkInitializationCompleted();
    }
}