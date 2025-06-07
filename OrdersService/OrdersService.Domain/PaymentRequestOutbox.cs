namespace OrdersService.Domain;

public sealed record PaymentRequestOutbox(Guid Id, string Payload, bool IsSent, DateTimeOffset CreatedOn);