using Common;
using Microsoft.EntityFrameworkCore;
using OrdersService.Domain;
using OrdersService.Infrastructure;
using OrdersService.Infrastructure.Db;

namespace Tests;

public class OrdersReadonlyRepositoryTests
{
    private AppDbContext GetDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(databaseName: dbName)
        .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetOrdersAsync_ReturnsAllOrders()
    {
        // Arrange
        var context = GetDbContext(nameof(GetOrdersAsync_ReturnsAllOrders));
        context.Orders.AddRange(
            new Order (Guid.NewGuid(), 1, 1, null, OrderStatus.New),
            new Order (Guid.NewGuid(), 2, 1, "string", OrderStatus.Finished)
        );
        await context.SaveChangesAsync();

        var repo = new OrdersReadonlyRepository(context);

        // Act
        var result = await repo.GetOrdersAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetOrderAsync_ReturnsOrder_WhenExists()
    {
        // Arrange
        var context = GetDbContext(nameof(GetOrderAsync_ReturnsOrder_WhenExists));
        var orderId = Guid.NewGuid();
        var order = new Order(orderId, 1, 1, null, OrderStatus.New);
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var repo = new OrdersReadonlyRepository(context);

        // Act
        var result = await repo.GetOrderAsync(orderId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(orderId, result.Id);
    }

    [Fact]
    public async Task GetOrderAsync_ReturnsNull_WhenNotExists()
    {
        // Arrange
        var context = GetDbContext(nameof(GetOrderAsync_ReturnsNull_WhenNotExists));
        var repo = new OrdersReadonlyRepository(context);

        // Act
        var result = await repo.GetOrderAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}