using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Db;
using PaymentsService.UseCases;

namespace PaymentsService.Infrastructure;

internal sealed class RequestInboxesRepository(IServiceScopeFactory serviceScopeFactory) : IRequestInboxesRepository
{
    public async Task<PaymentRequestInbox[]> GetRequestInboxesAsync()
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var requests = await context.PaymentRequestInboxes
        .Where(p => !p.IsProcessed)
        .OrderBy(p => p.ReceivedOn)
        .Take(10)
        .ToArrayAsync();
        
        return requests;
    }

    public async Task MarkAsProcessedAsync(PaymentRequestInbox request, CancellationToken cancellationToken)
    {
        var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        await context.PaymentRequestInboxes
        .Where(r => r.Id == request.Id)
        .ExecuteUpdateAsync(r => r.SetProperty(p => p.IsProcessed, true), cancellationToken);
        
        await context.SaveChangesAsync(cancellationToken);
    }
}