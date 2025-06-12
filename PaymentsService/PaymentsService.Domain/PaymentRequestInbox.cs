namespace PaymentsService.Domain;

public record PaymentRequestInbox(Guid Id, string Payload, bool IsProcessed, DateTimeOffset ReceivedOn);