namespace Common;

public record PaymentRequestDto(Guid Id, int UserId, uint Amount);