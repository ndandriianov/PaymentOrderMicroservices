using System.Text.Json;
using Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Db;
using PaymentsService.UseCases;

namespace PaymentsService.Infrastructure;

internal sealed class RequestProcessingService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<RequestProcessingService> logger) : BackgroundService
{ 
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessRequest(stoppingToken);
        }
    }

    private async Task ProcessRequest(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var accountsRepository = scope.ServiceProvider.GetRequiredService<IAccountsRepository>();
        
        await using var tx = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var request = await context.PaymentRequestInboxes.FromSqlRaw(
                """
                SELECT * FROM "PaymentRequestInboxes"
                WHERE "IsProcessed" = false
                ORDER BY "ReceivedOn"
                FOR UPDATE SKIP LOCKED 
                LIMIT 1
                """)
            .FirstOrDefaultAsync(cancellationToken);

            if (request is null)
            {
                await tx.RollbackAsync(cancellationToken);
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
                return;
            }
        
            logger.LogInformation("Processing request: {id}", request.Id);

            var dto = JsonSerializer.Deserialize<PaymentRequestDto>(request.Payload);

            if (dto == null)
            {
                logger.LogError("Invalid payload: {Payload}", request.Payload);
                request.IsProcessed = true;
                await context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return;
            }

            bool success;

            try
            {
                success = await accountsRepository.WithdrawAsync(dto.UserId, dto.Amount);
            }
            catch (ArgumentException e)
            {
                success = false;
            }
             

            var response = new ResponseDto(
                OrderId: dto.OrderId,
                Succeed: success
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
        catch (Exception e)
        {
            await tx.RollbackAsync(cancellationToken);
        }
    }
}