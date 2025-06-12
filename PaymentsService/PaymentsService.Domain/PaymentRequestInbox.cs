namespace PaymentsService.Domain;

public class PaymentRequestInbox(Guid id, string payload, bool isProcessed, DateTimeOffset receivedOn)
{
    public Guid Id { get; init; } = id;
    
    public string Payload { get; init; } = payload;
    
    public bool IsProcessed { get; set; } = isProcessed;
    
    public DateTimeOffset ReceivedOn { get; init; } = receivedOn;
}