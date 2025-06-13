using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrdersService.Infrastructure.Db;

namespace OrdersService.Infrastructure;

internal sealed class RequestSender(
    IServiceScopeFactory serviceScopeFactory,
    IProducer<string, string> producer,
    ILogger<RequestSender> logger,
    string topic) : BackgroundService
{
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        producer.InitTransactions(TimeSpan.FromSeconds(5));
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendRequestAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "error sending request");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task SendRequestAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var request = await context.PaymentRequestOutboxes
        .Where(r => !r.IsSent)
        .OrderBy(n => n.CreatedOn)
        .FirstOrDefaultAsync(stoppingToken);

        if (request is null)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            return;
        }
        
        producer.BeginTransaction();
        await using var tx = await context.Database.BeginTransactionAsync(stoppingToken);

        try
        {
            var result = await producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = request.Id.ToString(), Value = request.Payload
            }, stoppingToken);

            if (result.Status != PersistenceStatus.Persisted) throw new Exception("kafka message failed");

            await context.PaymentRequestOutboxes
            .Where(r => r.Id == request.Id)
            .ExecuteUpdateAsync(
                r => r.SetProperty(re => re.IsSent, true),
                stoppingToken
            );
            
            producer.CommitTransaction();
            await tx.CommitAsync(stoppingToken);
        }
        catch (Exception e)
        {
            logger.LogError(e, "error sending request");
            
            producer.AbortTransaction();
            await tx.RollbackAsync(stoppingToken);
        }
    }
}