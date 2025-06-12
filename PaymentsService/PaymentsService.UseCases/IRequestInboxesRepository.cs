using PaymentsService.Domain;

namespace PaymentsService.UseCases;

public interface IRequestInboxesRepository
{
    Task<PaymentRequestInbox[]> GetRequestInboxesAsync();
    
    Task MarkAsProcessedAsync(PaymentRequestInbox requestInbox, CancellationToken cancellationToken);
}