using Common;
using Microsoft.Extensions.DependencyInjection;
using OrdersService.Domain;
using OrdersService.Infrastructure;

namespace OrdersService.UseCases;

internal sealed class OrdersService(ISendPaymentRequestOutbox outbox, IServiceScopeFactory serviceScopeFactory) : IOrdersService
{
    public async Task<Guid> CreateOrderAsync(int userId, uint amount, string? description, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        
        var order = new Order(
            id: id,
            userId: userId,
            amount: amount,
            description: description,
            status: OrderStatus.New
        );
        
        await outbox.CreateOrderAsync(order, cancellationToken);
        
        return id;
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var ordersRepository = scope.ServiceProvider.GetRequiredService<IOrdersReadonlyRepository>();
        
        return await ordersRepository.GetOrdersAsync(cancellationToken);
    }

    public async Task<Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var ordersRepository = scope.ServiceProvider.GetRequiredService<IOrdersReadonlyRepository>();
        
        return await ordersRepository.GetOrderAsync(id, cancellationToken);
    }
}