using System;
using Avalonia;
using CakeTime.Domain;
using CakeTime.Presentation;
using CakeTime.Presentation.DI;
using Microsoft.Extensions.DependencyInjection;

namespace CakeTime.Desktop;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        var services = new ServiceCollection();
        services.AddCakeTimeServices();
        services.AddSingleton<IStoragePathProvider, DesktopStoragePathProvider>();
        App.Services = services.BuildServiceProvider();

        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
    }
}
