using Common;
using OrdersService.Domain;

namespace OrdersService.UseCases;

internal sealed class OrdersService(ISendPaymentRequestOutbox outbox) : IOrdersService
{
    public async Task CreateOrderAsync(int userId, uint amount, string? description, CancellationToken cancellationToken)
    {
        var order = new Order(
            Id: Guid.NewGuid(),
            UserId: userId,
            Amount: amount,
            Description: description,
            Status: OrderStatus.New
        );
        
        await outbox.CreateOrderAsync(order, cancellationToken);
    }
}