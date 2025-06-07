using Microsoft.Extensions.DependencyInjection;

namespace PaymentsService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IAccountsService, AccountsService>();
        
        return services;
    }
}