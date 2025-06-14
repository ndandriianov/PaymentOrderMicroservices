using PaymentsService.Domain;

namespace PaymentsService.UseCases;

public interface IAccountsService
{
    Task CreateAccountAsync(int id);
    Task<bool> ReplenishAccountAsync(int id, uint amount);
    Task<uint> GetBalanceAsync(int id);
    
    Task<IEnumerable<Account>> GetAccountsAsync();
}