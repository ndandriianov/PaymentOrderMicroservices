namespace Common;

public record PaymentRequestDto(Guid OrderId, int UserId, uint Amount);