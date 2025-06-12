using Microsoft.EntityFrameworkCore;
using PaymentsService.Domain;

namespace PaymentsService.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts { get; set; }
    public DbSet<PaymentRequestInbox> PaymentRequestInboxes { get; set; }
    public DbSet<ResponseOutbox> ResponseOutboxes { get; set; }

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

        modelBuilder.Entity<PaymentRequestInbox>(e =>
        {
            e.HasKey(a => a.Id);

            e.Property(p => p.Payload).IsRequired();

            e.Property(p => p.IsProcessed).IsRequired();

            e.Property(p => p.ReceivedOn).IsRequired();
        });

        modelBuilder.Entity<ResponseOutbox>(e =>
        {
            e.HasKey(a => a.Id);

            e.Property(a => a.Payload).IsRequired();

            e.Property(a => a.IsSent).IsRequired();

            e.Property(a => a.CreatedOn).IsRequired();
        });
    }
}