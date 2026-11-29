using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CakeTime.Application;
using CakeTime.Domain;
using CakeTime.Infrastructure;
using CakeTime.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CakeTime;

public partial class App : Avalonia.Application
{
    public IServiceProvider Services { get; }

    public App()
    {
        // Каталог данных:
        // Windows: %LOCALAPPDATA%\CakeTime
        // Android: Context.FilesDir (rezolveруется здесь, Infrastructure остаётся чистой)
        string dataDirectory;
#if __ANDROID__
        dataDirectory = Android.App.Application.Context!.FilesDir!.AbsolutePath;
#else
        dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CakeTime");
#endif

        var services = new ServiceCollection();

        services.AddSingleton<LocalDBService>(_ => new LocalDBService(dataDirectory));
        services.AddSingleton<IEventRepository>(
            _ => new EventRepository(_.GetRequiredService<LocalDBService>()));
        services.AddSingleton<EventService>();
        services.AddTransient<MainViewModel>(
            _ => new MainViewModel(dataDirectory, _.GetRequiredService<EventService>()));

        Services = services.BuildServiceProvider();
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = CreateMainView();
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactory)
        {
            singleViewFactory.MainViewFactory = CreateMainView;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private Views.MainWindow CreateMainView()
    {
        var viewModel = Services.GetRequiredService<MainViewModel>();
        return new Views.MainWindow(viewModel);
    }
}
