using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using CakeTime.Domain;
using CakeTime.Presentation;
using CakeTime.Presentation.DI;
using Microsoft.Extensions.DependencyInjection;

namespace CakeTime.Android;

[Application]
public class Application : AvaloniaAndroidApplication<App>
{
    protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
    {
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        var services = new ServiceCollection();
        services.AddCakeTimeServices();
        services.AddSingleton<IStoragePathProvider, AndroidStoragePathProvider>();
        App.Services = services.BuildServiceProvider();

        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }
}
