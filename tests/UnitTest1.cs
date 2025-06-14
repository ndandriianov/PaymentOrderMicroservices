using Microsoft.EntityFrameworkCore;
using PaymentsService.Domain;
using PaymentsService.Infrastructure;
using PaymentsService.Infrastructure.Db;

namespace tests;

public class ConcurrencyTest
{
    private static AppDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(databaseName: dbName)
        .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task WithdrawAndReplenish_ShouldHandleConcurrency()
    {
        const int accountId = 1;
        const uint startBalance = 100;
        const uint withdrawAmount = 10;
        const uint replenishAmount = 50;

        var dbName = Guid.NewGuid().ToString();

        // Создаём аккаунт
        await using (var context = CreateDbContext(dbName))
        {
            context.Accounts.Add(new Account(accountId) { Balance = startBalance });
            await context.SaveChangesAsync();
        }

        var task1 = Task.Run(async () =>
        {
            await using var context = CreateDbContext(dbName);
            await using var tx = await context.Database.BeginTransactionAsync();

            var repo = new AccountsRepository(context);
            var success = await repo.WithdrawAsync(accountId, withdrawAmount);

            Assert.True(success);
            await Task.Delay(300); // задержка перед коммитом, чтобы поток 2 успел попытаться

            await tx.CommitAsync();
        });

        var task2 = Task.Run(async () =>
        {
            await Task.Delay(100); // пусть поток 1 успеет сделать SaveChanges()

            await using var context = CreateDbContext(dbName);
            var repo = new AccountsRepository(context);
            var success = await repo.ReplenishAsync(accountId, replenishAmount);

            Assert.True(success);
        });

        await Task.WhenAll(task1, task2);

        // Проверяем итоговый баланс
        await using (var context = CreateDbContext(dbName))
        {
            var acc = await context.Accounts.SingleAsync(a => a.Id == accountId);
            Assert.Equal(startBalance - withdrawAmount + replenishAmount, acc.Balance);
        }
    }
}