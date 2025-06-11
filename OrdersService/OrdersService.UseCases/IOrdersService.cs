namespace OrdersService.UseCases;

public interface IOrdersService
{
    Task CreateOrderAsync(int userId, uint amount, string? description, CancellationToken cancellationToken);
}