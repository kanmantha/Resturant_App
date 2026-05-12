// ReservationService - Entity Framework DbContext for the reservation database
// Uses SQLite as the backend store, auto-creates the database on startup

using Microsoft.EntityFrameworkCore;
using ReservationService.Models;

namespace ReservationService.Data;

/// <summary>
/// Database context for reservation data
/// </summary>
public class ReservationDbContext : DbContext
{
    public ReservationDbContext(DbContextOptions<ReservationDbContext> options) : base(options) { }

    /// <summary>Reservations table</summary>
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure the Reservation entity with proper constraints and indexes
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id);                              // Primary key
            entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.TimeSlot).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.ReservationDate);               // Fast lookup by date
            entity.HasIndex(e => e.Status);                        // Fast filtering by status
        });
    }
}
