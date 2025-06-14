using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
        
        services.AddSingleton<IConsumer<string, string>>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = configuration["Kafka:GroupId"],
                EnableAutoCommit = false,
                AutoOffsetReset = AutoOffsetReset.Latest,
                IsolationLevel = IsolationLevel.ReadCommitted,
            };

            return new ConsumerBuilder<string, string>(config).Build();
        });

        services.AddSingleton(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                EnableIdempotence = true,
                TransactionalId = "payments-sender",
                Acks = Acks.All,
            };

            return new ProducerBuilder<string, string>(config).Build();
        });
        
        services.AddHostedService(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var serviceScopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<RequestConsumer>>();
            var consumer = sp.GetRequiredService<IConsumer<string, string>>();
            var topic = configuration["Kafka:Topic"];

            return new RequestConsumer(serviceScopeFactory, logger, consumer, topic);
        });

        services.AddHostedService(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var serviceScopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<ResponseSender>>();
            var producer = sp.GetRequiredService<IProducer<string, string>>();
            var topic = configuration["Kafka:SecondTopic"];

            return new ResponseSender(serviceScopeFactory, producer, logger, topic);
        });
        
        services.AddHostedService<RequestProcessingService>();

        services.AddScoped<IAccountsRepository, AccountsRepository>();
        
        return services;
    }
}