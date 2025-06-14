using Common;

namespace OrdersService.Domain;

public sealed class Order(Guid id, int userId, uint amount, string? description, OrderStatus status)
{
    public Guid Id { get; init; } = id;
    
    public int UserId { get; init; } = userId;
    
    public uint Amount { get; init; } = amount;

    public string? Description { get; init; } = description;
    
    public OrderStatus Status { get; set; } = status;
}