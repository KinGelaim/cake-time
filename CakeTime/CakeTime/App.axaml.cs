using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CakeTime.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CakeTime;

public partial class App : Avalonia.Application
{
    public IServiceProvider Services { get; }

    public App()
    {
        var services = new ServiceCollection();

        services.AddTransient<MainViewModel>();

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
