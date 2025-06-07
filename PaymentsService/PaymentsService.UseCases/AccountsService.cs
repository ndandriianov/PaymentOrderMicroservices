using Microsoft.Extensions.DependencyInjection;
using PaymentsService.Domain;

namespace PaymentsService.UseCases;

public sealed class AccountsService(IServiceScopeFactory serviceScopeFactory) : IAccountsService
{
    public async Task CreateAccountAsync(int id)
    {
        var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetService<IAccountsRepository>();
        
        await accountsRepository.AddAsync(new Account(id));
    }

    public async Task<bool> ReplenishAccountAsync(int id, uint amount)
    {
        var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetService<IAccountsRepository>();
        
        return await accountsRepository.ReplenishAsync(id, amount);
    }

    public async Task<uint> GetBalanceAsync(int id)
    {
        var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetService<IAccountsRepository>();
        
        var account = await accountsRepository.GetAccountAsync(id);
        if (account is null) throw new KeyNotFoundException($"Account id={id} not found");
        
        return account.Balance;
    }
}