namespace Common;

public record CreateOrderBody(int UserId, uint Amount, string? Description);