namespace PaymentsService.Domain;

public record ResponseOutbox(Guid Id, string Payload, bool IsSent, DateTimeOffset CreatedOn);