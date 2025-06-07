using System.Text.Json;
using Common;
using OrdersService.Domain;
using OrdersService.Infrastructure.Db;

namespace OrdersService.Infrastructure;

internal sealed class SendPaymentRequestService(AppDbContext dbContext)
{
    public async Task CreatePaymentRequestAsync(Order order, CancellationToken cancellationToken)
    {
        var dto = new PaymentRequestDto(order.Id, order.UserId, order.Amount);
        var payload = JsonSerializer.Serialize(dto);

        var outbox = new PaymentRequestOutbox(
            Guid.NewGuid(),
            payload,
            false,
            DateTimeOffset.UtcNow
        );
        
        await dbContext.PaymentRequestOutboxes.AddAsync(outbox, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}