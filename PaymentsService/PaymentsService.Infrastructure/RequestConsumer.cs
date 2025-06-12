using System.Text.Json;
using Common;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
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
            catch (OperationCanceledException) {}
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

                await ProcessMessageAsync(dto, result, cancellationToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error while consuming message");
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }


    private async Task ProcessMessageAsync(PaymentRequestDto dto, ConsumeResult<string, string> result, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var inbox = new PaymentRequestInbox(
            id: dto.OrderId,
            payload: JsonSerializer.Serialize(dto),
            isProcessed: false,
            receivedOn: DateTimeOffset.UtcNow
        );

        await using var tx = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await context.PaymentRequestInboxes.AddAsync(inbox, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            
            await tx.CommitAsync(cancellationToken);
            consumer.Commit(result);
        }
        catch (DbUpdateException e)
        {
            consumer.Commit(result);
            await tx.RollbackAsync(cancellationToken);
        }
    }
}