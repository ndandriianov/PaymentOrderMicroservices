using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Infrastructure.Db;

namespace PaymentsService.Infrastructure;

internal sealed class ResponseSender(
    IServiceScopeFactory serviceScopeFactory,
    IProducer<string, string> producer,
    ILogger<ResponseSender> logger,
    string topic) : BackgroundService
{
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        producer.InitTransactions(TimeSpan.FromSeconds(5));
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendResponseAsync(stoppingToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "error sending response");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task SendResponseAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await using var tx = await context.Database.BeginTransactionAsync(stoppingToken);

        var response = await context.ResponseOutboxes
        .FromSqlRaw(
            """
            SELECT * FROM "ResponseOutboxes"
            WHERE "IsSent" = false
            ORDER BY "CreatedOn"
            FOR UPDATE SKIP LOCKED 
            LIMIT 1
            """)
        .FirstOrDefaultAsync(stoppingToken);

        if (response is null)
        {
            await tx.RollbackAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            return;
        }

        producer.BeginTransaction();

        try
        {
            var result = await producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = response.Id.ToString(), Value = response.Payload
            }, stoppingToken);

            if (result.Status != PersistenceStatus.Persisted) throw new Exception("kafka message failed");

            await context.ResponseOutboxes
            .Where(r => r.Id == response.Id)
            .ExecuteUpdateAsync(
                r => r.SetProperty(re => re.IsSent, true),
                stoppingToken
            );
            
            producer.CommitTransaction();
            await tx.CommitAsync(stoppingToken);
        }
        catch (Exception e)
        {
            logger.LogError(e, "error sending response");
            
            producer.AbortTransaction();
            await tx.RollbackAsync(stoppingToken);
        }
    }
}