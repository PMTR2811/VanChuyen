using Microsoft.EntityFrameworkCore;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Parcel> Parcels => Set<Parcel>();
    public DbSet<DeliveryAssignment> DeliveryAssignments => Set<DeliveryAssignment>();
    public DbSet<TrackingHistory> TrackingHistories => Set<TrackingHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Parcel>()
            .HasIndex(p => p.TrackingCode)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<Parcel>()
            .Property(p => p.CurrentStatus)
            .HasConversion<string>();

        modelBuilder.Entity<Parcel>()
            .Property(p => p.CodStatus)
            .HasConversion<string>();

        modelBuilder.Entity<TrackingHistory>()
            .Property(t => t.Status)
            .HasConversion<string>();
    }
}