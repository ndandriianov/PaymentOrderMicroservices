using OrdersService.Domain;

namespace OrdersService.UseCases;

public interface ISendPaymentRequestOutbox
{
    Task CreateOrderAsync(Order order, CancellationToken cancellationToken);
}