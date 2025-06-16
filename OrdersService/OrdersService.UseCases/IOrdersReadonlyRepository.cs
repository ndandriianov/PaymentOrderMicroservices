using OrdersService.Domain;

namespace OrdersService.UseCases;

public interface IOrdersReadonlyRepository
{
    Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken);
    Task<Order?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken);
}