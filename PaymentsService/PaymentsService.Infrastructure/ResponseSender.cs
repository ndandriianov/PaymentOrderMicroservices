using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Infrastructure.Db;

namespace PaymentsService.Infrastructure;

public class ResponseSender(
    IServiceScopeFactory serviceScopeFactory,
    IProducer<string, string> producer,
    ILogger<ResponseSender> logger,
    string topic) : BackgroundService
{
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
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
        
        var response = await context.ResponseOutboxes
        .Where(r => !r.IsSent)
        .OrderBy(r => r.CreatedOn)
        .FirstOrDefaultAsync(stoppingToken);

        if (response is null)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            return;
        }
        
        var result = await producer.ProduceAsync(topic, new Message<string, string>
        {
            Key = response.Id.ToString(), Value = response.Payload
        }, stoppingToken);

        if (result.Status == PersistenceStatus.Persisted)
        {
            await context.ResponseOutboxes
            .Where(r => r.Id == response.Id)
            .ExecuteUpdateAsync(
                r => r.SetProperty(re => re.IsSent, true),
                stoppingToken
            );
        }
    }
}