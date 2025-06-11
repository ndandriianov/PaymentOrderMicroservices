using OrdersService.Domain;

namespace OrdersService.UseCases;

public interface ISendPaymentRequestOutbox
{
    Task CreatePaymentRequestAsync(Order order, CancellationToken cancellationToken);
}