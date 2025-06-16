using Microsoft.Extensions.DependencyInjection;
using PaymentsService.Domain;

namespace PaymentsService.UseCases;

internal sealed class AccountsService(IServiceScopeFactory serviceScopeFactory) : IAccountsService
{
    public async Task CreateAccountAsync(int id)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetRequiredService<IAccountsRepository>();
        
        await accountsRepository.AddAsync(new Account(id));
    }

    public async Task<bool> ReplenishAccountAsync(int id, uint amount)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetRequiredService<IAccountsRepository>();
        
        return await accountsRepository.ReplenishAsync(id, amount);
    }

    public async Task<uint> GetBalanceAsync(int id)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetRequiredService<IAccountsRepository>();
        
        var account = await accountsRepository.GetAccountAsync(id);
        if (account is null) throw new KeyNotFoundException($"Account id={id} not found");
        
        return account.Balance;
    }

    public async Task<IEnumerable<Account>> GetAccountsAsync()
    {
        using var scope = serviceScopeFactory.CreateScope();
        var accountsRepository = scope.ServiceProvider.GetRequiredService<IAccountsRepository>();
        
        var accounts = await accountsRepository.GetAccountsAsync();
        return accounts;
    }
}