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
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = await SendRequestAsync(stoppingToken);

                if (result == SendResult.AllSent) await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while sending notifications");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task<SendResult> SendRequestAsync(CancellationToken stoppingToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var requests = await context.PaymentRequestOutboxes
        .Where(r => !r.IsSent)
        .OrderBy(n => n.CreatedOn)
        .Take(2)
        .ToListAsync(stoppingToken);

        if (requests.Count == 0) return SendResult.AllSent;
        
        var request = requests.First();

        var result = await producer.ProduceAsync(topic, new Message<string, string>
        {
            Key = request.Id.ToString(), Value = request.Payload
        }, stoppingToken);

        if (result.Status == PersistenceStatus.Persisted)
        {
            await context.PaymentRequestOutboxes
            .Where(r => r.Id == request.Id)
            .ExecuteUpdateAsync(
                r => r.SetProperty(re => re.IsSent, true),
                stoppingToken
            );
        }

        return requests.Count == 1
        ? SendResult.AllSent
        : SendResult.HasMore;
    }
    
    
    private enum SendResult
    {
        AllSent,
        HasMore
    }
}