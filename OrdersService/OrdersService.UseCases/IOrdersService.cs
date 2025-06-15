using OrdersService.Domain;

namespace OrdersService.UseCases;

public interface IOrdersService
{
    Task<Guid> CreateOrderAsync(int userId, uint amount, string? description, CancellationToken cancellationToken);
    
    Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken);
    
    Task<Order?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken);
}