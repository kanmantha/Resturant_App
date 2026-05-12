// TakeoutService - EF Core DbContext for takeout order management

using Microsoft.EntityFrameworkCore;
using TakeoutService.Models;

namespace TakeoutService.Data;

/// <summary>
/// Database context for takeout orders with SQLite backend
/// </summary>
public class TakeoutDbContext : DbContext
{
    public TakeoutDbContext(DbContextOptions<TakeoutDbContext> options) : base(options) { }

    public DbSet<TakeoutOrder> TakeoutOrders => Set<TakeoutOrder>();
    public DbSet<TakeoutOrderItem> TakeoutOrderItems => Set<TakeoutOrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TakeoutOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.OrderDate);
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<TakeoutOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ItemName).IsRequired().HasMaxLength(200);
            entity.HasOne(e => e.TakeoutOrder)
                  .WithMany(o => o.Items)
                  .HasForeignKey(e => e.TakeoutOrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
