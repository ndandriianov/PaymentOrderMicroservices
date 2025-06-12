using Common;

namespace OrdersService.Domain;

public sealed record Order(Guid Id, int UserId, uint Amount, string? Description, OrderStatus Status);