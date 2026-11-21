using HomeSense.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeSense.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices { get; set; }
    public DbSet<TelemetryReading> TelemetryReadings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasIndex(d => d.MacAddress).IsUnique();
            entity.Property(d => d.MacAddress).HasMaxLength(17).IsRequired();
            entity.Property(d => d.RoomName).HasMaxLength(64).IsRequired();
            entity.Property(d => d.ApiKey).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<TelemetryReading>(entity =>
        {
            entity.HasIndex(r => new { r.DeviceId, r.RecordedAtUtc });
            entity.HasOne(r => r.Device)
                .WithMany(d => d.Readings)
                .HasForeignKey(r => r.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}