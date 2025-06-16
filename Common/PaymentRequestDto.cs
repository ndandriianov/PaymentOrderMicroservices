namespace Common;

public sealed record PaymentRequestDto(Guid OrderId, int UserId, uint Amount);