using Microsoft.EntityFrameworkCore;
using OrdersService.Domain;

namespace OrdersService.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PaymentRequestOutbox> PaymentRequestOutboxes { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PaymentRequestOutbox>(e =>
        {
            e.HasKey(a => a.Id);
            
            e.Property(a => a.Payload)
            .IsRequired();
            
            e.Property(a => a.IsSent)
            .IsRequired();
            
            e.Property(a => a.CreatedOn)
            .IsRequired();
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(a => a.Id);

            e.Property(a => a.Amount).IsRequired();

            e.Property(a => a.Status).IsRequired();

            e.Property(a => a.UserId).IsRequired();

            e.Property(a => a.Description);
        });
    }
}