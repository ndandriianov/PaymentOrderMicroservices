using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Domain;

namespace PaymentsService.UseCases;

public class RequestProcessingService(
    IRequestInboxesRepository requestInboxesRepository,
    ILogger<RequestProcessingService> logger) : BackgroundService
{
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var requests = await requestInboxesRepository.GetRequestInboxesAsync();

                if (requests.Length == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                foreach (var request in requests)
                {
                    await ProcessRequest(request, stoppingToken);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, "error processing requests");
            }
        }
    }

    private async Task ProcessRequest(PaymentRequestInbox request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Processing request: {request.Id}");
        
        await requestInboxesRepository.MarkAsProcessedAsync(request, cancellationToken);
    }
}