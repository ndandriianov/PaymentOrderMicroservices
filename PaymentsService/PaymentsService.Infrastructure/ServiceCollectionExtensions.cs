using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentsService.Infrastructure.Db;
using PaymentsService.UseCases;

namespace PaymentsService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Default");
            options.UseNpgsql(connectionString);
        });
        services.AddHostedService<DatabaseMigrator>();

        services.AddScoped<IAccountsRepository, AccountsRepository>();
        
        return services;
    }
}