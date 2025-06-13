using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrdersService.Infrastructure.Db;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Default");
            options.UseNpgsql(connectionString);
        });

        services.AddHostedService<DatabaseMigrator>();
        
        services.AddSingleton(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                EnableIdempotence = true,
                TransactionalId = "orders-sender",
                Acks = Acks.All,
            };

            return new ProducerBuilder<string, string>(config).Build();
        });
        
        services.AddHostedService(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            
            var serviceScopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var producer = sp.GetRequiredService<IProducer<string, string>>();
            var logger = sp.GetRequiredService<ILogger<RequestSender>>();
            var topic = configuration["Kafka:Topic"];

            return new RequestSender(
                serviceScopeFactory,
                producer,
                logger,
                topic
            );
        });

        services.AddSingleton<ISendPaymentRequestOutbox, SendPaymentRequestOutbox>();
    }
}