using System.Text.Json;
using Common;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrdersService.Infrastructure.Db;

namespace OrdersService.Infrastructure;

public class ResponseConsumer(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<ResponseConsumer> logger,
    IConsumer<string, string> consumer,
    string topic) : BackgroundService
{
    private Task? _task;
    private const int Retries = 3;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe(topic);
        
        _task = Task.Run(() => ConsumeLoopAsync(stoppingToken), stoppingToken);
        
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
                logger.LogInformation("!!!!!!!!!! Consuming messages... !!!!!!!!!!");
                var result = consumer.Consume(cancellationToken);
                logger.LogInformation("!!!!!!!!!! Received a response !!!!!!!!!!");
                if (result.Message is null) continue;
                
                var dto = JsonSerializer.Deserialize<ResponseDto>(result.Message.Value);

                if (dto is null)
                {
                    logger.LogWarning("Received invalid response: {Message}", result.Message.Value);
                    continue;
                }
                
                await ProcessMessagesAsync(dto, result, cancellationToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error while consuming message");
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }

    private async Task ProcessMessagesAsync(ResponseDto dto, ConsumeResult<string, string> result, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        for (var i = 0; i < Retries; i++)
        {
            try
            {
                var order = await context.Orders.SingleOrDefaultAsync(o => o.Id == dto.OrderId,
                    cancellationToken: cancellationToken);

                if (order is null)
                {
                    logger.LogWarning("Received response with invalid orderId: {id}", dto.OrderId);
                    return;
                }

                order.Status = dto.Succeed ? OrderStatus.Finished : OrderStatus.Canceled;
                await context.SaveChangesAsync(cancellationToken);
                consumer.Commit(result);
                break;
            }
            catch (DbUpdateConcurrencyException) {}
        }
    }
}