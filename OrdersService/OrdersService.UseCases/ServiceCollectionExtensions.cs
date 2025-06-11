using Microsoft.Extensions.DependencyInjection;

namespace OrdersService.UseCases;

public static class ServiceCollectionExtensions
{
    public static void AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IOrdersService, OrdersService>();
    }
}