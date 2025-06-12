using System.Text.Json;
using Common;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Db;

namespace PaymentsService.Infrastructure;

public class RequestConsumer(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<RequestConsumer> logger,
    IConsumer<string, string> consumer,
    string topic) : BackgroundService
{
    private Task? _task;
    
    protected override Task ExecuteAsync(CancellationToken cancellationToken)
    {
        consumer.Subscribe(topic);
        
        _task = Task.Run(() => ConsumeLoopAsync(cancellationToken), cancellationToken);
        
        return Task.CompletedTask;
    }
    
    public async override Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping Kafka consumer…");
        consumer.Close();

        if (_task is not null)
        {
            try
            {
                await _task.WaitAsync(cancellationToken);
            }
            catch (OperationCanceledException) { }
        }

        await base.StopAsync(cancellationToken);
    }

    private async Task ConsumeLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                Console.WriteLine($"Consumer running at: {DateTime.Now}");
                var result = consumer.Consume(cancellationToken);
                
                logger.LogInformation("!!!!!!!!!! ReceivedMessage: {message}", result.Message.Value);
                
                if (result.Message is null) continue;

                var dto = JsonSerializer.Deserialize<PaymentRequestDto>(result.Message.Value);

                if (dto is null)
                {
                    logger.LogWarning("Received invalid transaction change: {Message}", result.Message.Value);
                    continue;
                }
                
                await ProcessMessageAsync(dto, cancellationToken);
                
                consumer.Commit(result);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error while consuming message");
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }
    
    
    private async Task ProcessMessageAsync(PaymentRequestDto dto, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var inbox = new PaymentRequestInbox(
            Id: Guid.NewGuid(),
            Payload: JsonSerializer.Serialize(dto),
            IsProcessed: false,
            ReceivedOn: DateTimeOffset.UtcNow
        );
        
        await context.PaymentRequestInboxes.AddAsync(inbox, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}