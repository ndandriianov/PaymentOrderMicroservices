using Microsoft.EntityFrameworkCore;
using OrdersService.Domain;
using OrdersService.Infrastructure.Db;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

internal sealed class OrdersReadonlyRepository(AppDbContext dbContext) : IOrdersReadonlyRepository
{
    public async Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken)
        => await dbContext.Orders.ToArrayAsync(cancellationToken);

    public async Task<Order?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken)
        => await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
}