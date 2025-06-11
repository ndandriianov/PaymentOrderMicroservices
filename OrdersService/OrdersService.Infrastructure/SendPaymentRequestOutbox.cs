using System.Text.Json;
using Common;
using Microsoft.Extensions.DependencyInjection;
using OrdersService.Domain;
using OrdersService.Infrastructure.Db;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

internal sealed class SendPaymentRequestOutbox(IServiceScopeFactory serviceScopeFactory) : ISendPaymentRequestOutbox
{
    public async Task CreatePaymentRequestAsync(Order order, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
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