using CakeTime.Application;
using CakeTime.Domain;
using CakeTime.Infrastructure;
using CakeTime.Presentation.ViewModels;
using Microsoft.Extensions.Logging;

namespace CakeTime;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => fonts.AddFont("DroidSansMono.ttf", "DroidSansMono"));

        builder.Services.AddTransient<MainViewModel>();

        builder.Services.AddSingleton<IEventRepository, EventRepository>();
        builder.Services.AddSingleton<EventService>();

        builder.Services.AddSingleton<INotificationSettingsRepository, NotificationSettingsRepository>();
        builder.Services.AddSingleton<NotificationSettingsService>();

        builder.Services.AddSingleton<NotificationService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if ANDROID
        builder.Services.AddSingleton<INotificationManagerService, Platforms.Android.Services.NotificationManagerService>();
        builder.Services.AddSingleton<IPermissionsService, Platforms.Android.Services.PermissionsService>();
#endif

        return builder.Build();
    }
}