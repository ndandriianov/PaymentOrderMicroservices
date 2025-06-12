using System.Text.Json;
using Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Db;

namespace PaymentsService.Infrastructure;

public class RequestProcessingService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<RequestProcessingService> logger) : BackgroundService
{ 
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var scope = serviceScopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            try
            {
                var requests = await context.PaymentRequestInboxes
                .Where(x => !x.IsProcessed)
                .OrderBy(x => x.ReceivedOn)
                .Take(10)
                .ToArrayAsync(stoppingToken);

                if (requests.Length == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                foreach (var request in requests)
                {
                    await ProcessRequest(request, context, stoppingToken);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, "error processing requests");
            }
        }
    }

    private async Task ProcessRequest(PaymentRequestInbox request, AppDbContext context, CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing request: {id}", request.Id);

        var dto = JsonSerializer.Deserialize<PaymentRequestDto>(request.Payload);

        if (dto == null)
        {
            logger.LogError("Invalid payload: {Payload}", request.Payload);
            request.IsProcessed = true;
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        bool succeed;
        await using var tx = await context.Database.BeginTransactionAsync(cancellationToken);
        var existing = await context.Accounts.SingleOrDefaultAsync(a => a.Id == dto.UserId, cancellationToken);

        if (existing is null || existing.Balance < dto.Amount) succeed = false;
        else
        {
            existing.Balance -= dto.Amount;
            succeed = true;
        }

        var response = new ResponseDto(
            OrderId: dto.OrderId,
            Succeed: succeed
        );

        var outbox = new ResponseOutbox(
            Id: dto.OrderId,
            Payload: JsonSerializer.Serialize(response),
            IsSent: false,
            CreatedOn: DateTimeOffset.UtcNow
        );

        await context.ResponseOutboxes.AddAsync(outbox, cancellationToken);
        request.IsProcessed = true;
        
        await context.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
    }
}