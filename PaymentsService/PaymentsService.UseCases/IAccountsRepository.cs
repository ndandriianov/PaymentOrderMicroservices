using PaymentsService.Domain;

namespace PaymentsService.UseCases;

public interface IAccountsRepository
{
    public Task AddAsync(Account account);
    
    public Task<bool> ReplenishAsync(int id, uint amount);
    
    public Task<bool> WithdrawAsync(int id, uint amount);
    
    public Task<Account?> GetAccountAsync(int id);
    
    public Task<IEnumerable<Account>> GetAccountsAsync();
}