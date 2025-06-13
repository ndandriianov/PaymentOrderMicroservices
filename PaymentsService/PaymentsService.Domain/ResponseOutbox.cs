namespace PaymentsService.Domain;

public sealed record ResponseOutbox(Guid Id, string Payload, bool IsSent, DateTimeOffset CreatedOn);