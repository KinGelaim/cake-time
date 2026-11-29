using CakeTime.Application;
using CakeTime.Domain;
using CakeTime.Infrastructure;
using CakeTime.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CakeTime.Presentation.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCakeTimeServices(this IServiceCollection services)
    {
        services.AddSingleton<IEventRepository, EventRepository>();
        services.AddSingleton<EventService>();
        services.AddSingleton<MainViewModel>();
        return services;
    }
}
