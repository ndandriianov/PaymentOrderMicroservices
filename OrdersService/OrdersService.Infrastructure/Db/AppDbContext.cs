using Microsoft.EntityFrameworkCore;
using OrdersService.Domain;

namespace OrdersService.Infrastructure.Db;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PaymentRequestOutbox> PaymentRequestOutboxes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PaymentRequestOutbox>(e =>
        {
            e.HasKey(a => a.Id);
            
            e.Property(a => a.Payload)
            .HasColumnName("Payload")
            .IsRequired();
            
            e.Property(a => a.IsSent)
            .HasColumnName("IsSent")
            .IsRequired();
            
            e.Property(a => a.CreatedOn)
            .HasColumnName("CreatedOn")
            .IsRequired();
        });
    }
}