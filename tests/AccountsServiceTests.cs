using Microsoft.Extensions.DependencyInjection;
using Moq;
using PaymentsService.Domain;
using PaymentsService.UseCases;

namespace Tests;

public class AccountsServiceTests
{
    private readonly Mock<IAccountsRepository> _accountsRepoMock = new Mock<IAccountsRepository>();
    private Mock<IServiceProvider> _serviceProviderMock = new Mock<IServiceProvider>();
    private Mock<IServiceScope> _serviceScopeMock = new Mock<IServiceScope>();
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();

    private AccountsService CreateService()
    {
        _serviceProviderMock = new Mock<IServiceProvider>();
        
        _serviceProviderMock.Setup(sp => sp.GetService(typeof(IAccountsRepository)))
        .Returns(_accountsRepoMock.Object);

        _serviceScopeMock = new Mock<IServiceScope>();
        _serviceScopeMock.SetupGet(s => s.ServiceProvider)
        .Returns(_serviceProviderMock.Object);

        _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        _serviceScopeFactoryMock.Setup(f => f.CreateScope())
        .Returns(_serviceScopeMock.Object);

        return new AccountsService(_serviceScopeFactoryMock.Object);
    }

    [Fact]
    public async Task CreateAccountAsync_CallsAddAsync()
    {
        var service = CreateService();

        await service.CreateAccountAsync(1);

        _accountsRepoMock.Verify(r => r.AddAsync(It.Is<Account>(a => a.Id == 1)), Times.Once);
    }

    [Fact]
    public async Task ReplenishAccountAsync_ReturnsTrue_WhenReplenishSucceeds()
    {
        _accountsRepoMock.Setup(r => r.ReplenishAsync(2, 100)).ReturnsAsync(true);

        var service = CreateService();

        var result = await service.ReplenishAccountAsync(2, 100);

        Assert.True(result);
        _accountsRepoMock.Verify(r => r.ReplenishAsync(2, 100), Times.Once);
    }

    [Fact]
    public async Task GetBalanceAsync_ReturnsBalance_WhenAccountExists()
    {
        _accountsRepoMock.Setup(r => r.GetAccountAsync(3))
        .ReturnsAsync(new Account(3) { Balance = 999 });

        var service = CreateService();

        var balance = await service.GetBalanceAsync(3);

        Assert.Equal(999u, balance);
    }

    [Fact]
    public async Task GetBalanceAsync_Throws_WhenAccountNotFound()
    {
        _accountsRepoMock.Setup(r => r.GetAccountAsync(3)).ReturnsAsync((Account?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetBalanceAsync(3));
    }

    [Fact]
    public async Task GetAccountsAsync_ReturnsAllAccounts()
    {
        var list = new List<Account> { new Account(1), new Account(2) };
        _accountsRepoMock.Setup(r => r.GetAccountsAsync()).ReturnsAsync(list);

        var service = CreateService();

        var result = await service.GetAccountsAsync();

        Assert.Equal(2, ((List<Account>)result).Count);
        _accountsRepoMock.Verify(r => r.GetAccountsAsync(), Times.Once);
    }
}