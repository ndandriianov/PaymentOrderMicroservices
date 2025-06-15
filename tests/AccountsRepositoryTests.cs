using Microsoft.EntityFrameworkCore;
using PaymentsService.Domain;
using PaymentsService.Infrastructure;
using PaymentsService.Infrastructure.Db;

namespace Tests;

public class AccountsRepositoryTests
{
    private AppDbContext GetDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(databaseName: dbName)
        .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldAddAccount_WhenAccountDoesNotExist()
    {
        var context = GetDbContext(nameof(AddAsync_ShouldAddAccount_WhenAccountDoesNotExist));
        var repo = new AccountsRepository(context);

        var account = new Account(1);
        await repo.AddAsync(account);

        var dbAccount = await context.Accounts.FindAsync(1);
        Assert.NotNull(dbAccount);
        Assert.Equal(0u, dbAccount.Balance);
    }

    [Fact]
    public async Task AddAsync_ShouldThrow_WhenAccountExists()
    {
        var context = GetDbContext(nameof(AddAsync_ShouldThrow_WhenAccountExists));
        var repo = new AccountsRepository(context);

        var account = new Account(1);
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => repo.AddAsync(new Account(1)));
    }

    [Fact]
    public async Task ReplenishAsync_ShouldIncreaseBalance_WhenValid()
    {
        var context = GetDbContext(nameof(ReplenishAsync_ShouldIncreaseBalance_WhenValid));
        var repo = new AccountsRepository(context);

        var account = new Account(2);
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();

        var result = await repo.ReplenishAsync(2, 20);

        Assert.True(result);
        var updated = await context.Accounts.FindAsync(2);
        Assert.Equal(20u, updated.Balance);
    }

    [Fact]
    public async Task ReplenishAsync_ShouldThrow_WhenAccountNotFound()
    {
        var context = GetDbContext(nameof(ReplenishAsync_ShouldThrow_WhenAccountNotFound));
        var repo = new AccountsRepository(context);

        await Assert.ThrowsAsync<ArgumentException>(() => repo.ReplenishAsync(999, 10));
    }

    [Fact]
    public async Task ReplenishAsync_ShouldThrow_WhenAmountIsZero()
    {
        var context = GetDbContext(nameof(ReplenishAsync_ShouldThrow_WhenAmountIsZero));
        var repo = new AccountsRepository(context);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repo.ReplenishAsync(1, 0));
    }

    [Fact]
    public async Task WithdrawAsync_ShouldDecreaseBalance_WhenEnoughMoney()
    {
        var context = GetDbContext(nameof(WithdrawAsync_ShouldDecreaseBalance_WhenEnoughMoney));
        var repo = new AccountsRepository(context);

        var account = new Account(3);
        account.Balance += 40;
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();

        var result = await repo.WithdrawAsync(3, 20);

        Assert.True(result);
        var updated = await context.Accounts.FindAsync(3);
        Assert.Equal(20u, updated.Balance);
    }

    [Fact]
    public async Task WithdrawAsync_ShouldThrow_WhenNotEnoughMoney()
    {
        var context = GetDbContext(nameof(WithdrawAsync_ShouldThrow_WhenNotEnoughMoney));
        var repo = new AccountsRepository(context);

        var account = new Account(4);
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => repo.WithdrawAsync(4, 20));
    }

    [Fact]
    public async Task WithdrawAsync_ShouldThrow_WhenAccountNotFound()
    {
        var context = GetDbContext(nameof(WithdrawAsync_ShouldThrow_WhenAccountNotFound));
        var repo = new AccountsRepository(context);

        await Assert.ThrowsAsync<ArgumentException>(() => repo.WithdrawAsync(999, 10));
    }

    [Fact]
    public async Task WithdrawAsync_ShouldThrow_WhenAmountIsZero()
    {
        var context = GetDbContext(nameof(WithdrawAsync_ShouldThrow_WhenAmountIsZero));
        var repo = new AccountsRepository(context);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repo.WithdrawAsync(1, 0));
    }

    [Fact]
    public async Task GetAccountAsync_ShouldReturnAccount_WhenExists()
    {
        var context = GetDbContext(nameof(GetAccountAsync_ShouldReturnAccount_WhenExists));
        var repo = new AccountsRepository(context);

        var account = new Account(5);
        account.Balance += 1;
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();

        var result = await repo.GetAccountAsync(5);
        Assert.NotNull(result);
        Assert.Equal(1u, result.Balance);
    }

    [Fact]
    public async Task GetAccountAsync_ShouldReturnNull_WhenNotFound()
    {
        var context = GetDbContext(nameof(GetAccountAsync_ShouldReturnNull_WhenNotFound));
        var repo = new AccountsRepository(context);

        var result = await repo.GetAccountAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAccountsAsync_ShouldReturnAllAccounts()
    {
        var context = GetDbContext(nameof(GetAccountsAsync_ShouldReturnAllAccounts));
        var repo = new AccountsRepository(context);

        await context.Accounts.AddAsync(new Account(1));
        await context.Accounts.AddAsync(new Account(2));
        await context.SaveChangesAsync();

        var result = await repo.GetAccountsAsync();
        Assert.NotNull(result);
        Assert.Equal(2, await context.Accounts.CountAsync());
    }
}