using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PaymentsService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IAccountsService, AccountsService>();

        services.AddHostedService(sp =>
        {
            var requestInboxesRepository = sp.GetRequiredService<IRequestInboxesRepository>();
            var logger = sp.GetRequiredService<ILogger<RequestProcessingService>>();
            
            return new RequestProcessingService(requestInboxesRepository, logger);
        });
        
        return services;
    }
}