using System.Text.Json;
using Common;
using Microsoft.Extensions.DependencyInjection;
using OrdersService.Domain;
using OrdersService.Infrastructure.Db;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

internal sealed class SendPaymentRequestOutbox(IServiceScopeFactory serviceScopeFactory) : ISendPaymentRequestOutbox
{
    public async Task CreateOrderAsync(Order order, CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var dto = new PaymentRequestDto(
                OrderId: order.Id,
                UserId: order.UserId,
                Amount: order.Amount
            );

            var payload = JsonSerializer.Serialize(dto);

            var outbox = new PaymentRequestOutbox(
                dto.OrderId,
                payload,
                false,
                DateTimeOffset.UtcNow
            );

            await dbContext.PaymentRequestOutboxes.AddAsync(outbox, cancellationToken);
            await dbContext.Orders.AddAsync(order, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            await tx.CommitAsync(cancellationToken);
        }
        catch (Exception e)
        {
            await tx.RollbackAsync(cancellationToken);
            throw new Exception($"Failed to create order: {e.Message}");
        }
    }
}