using Microsoft.EntityFrameworkCore;
using PaymentsService.Domain;
using PaymentsService.Infrastructure.Db;
using PaymentsService.UseCases;

namespace PaymentsService.Infrastructure;

internal sealed class AccountsRepository(AppDbContext dbContext) : IAccountsRepository
{
    public async Task AddAsync(Account account)
    {
        var exists = await dbContext.Accounts.AnyAsync(a => a.Id == account.Id);
        if (exists) throw new ArgumentException($"Account with id {account.Id} already exists.");
        
        await dbContext.Accounts.AddAsync(account);

        try
        {
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Account {account.Id} has been successfully added.");
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException?.Message.Contains("duplicate key") == true) 
                throw new ArgumentException($"Account with id {account.Id} already exists.");
        }
    }


    public async Task<bool> ReplenishAsync(int id, uint amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        for (var retry = 0; retry < 3; retry++)
        {
            var existing = await dbContext.Accounts.SingleOrDefaultAsync(a => a.Id == id);
            if (existing is null) throw new ArgumentException($"Account with id {id} does not exist.");

            existing.Balance += amount;

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException) {}
        }

        return false;
    }


    public async Task<bool> WithdrawAsync(int id, uint amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        for (var retry = 0; retry < 3; retry++)
        {
            var existing = await dbContext.Accounts.SingleOrDefaultAsync(a => a.Id == id);
            if (existing is null) throw new ArgumentException($"Account with id {id} does not exist.");
            if (existing.Balance < amount) throw new InvalidOperationException($"Account with id {id} does not have enough balance.");
            
            existing.Balance -= amount;

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException) {}
        }
        
        return false;
    }
    
    
    public async Task<Account?> GetAccountAsync(int id) => await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == id);
    
    
    public async Task<IEnumerable<Account>> GetAccountsAsync() => await dbContext.Accounts.ToListAsync();
}