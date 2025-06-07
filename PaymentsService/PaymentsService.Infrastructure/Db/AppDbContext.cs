using Microsoft.EntityFrameworkCore;
using PaymentsService.Domain;

namespace PaymentsService.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            
            e.Property(a => a.Balance).IsRequired();
            
            e.Property(a => a.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken()
            .HasColumnType("bytea")
            .ValueGeneratedOnAddOrUpdate();
        });
    }
}