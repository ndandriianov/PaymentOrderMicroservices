namespace Common;

public sealed record CreateOrderBody(int UserId, uint Amount, string? Description);