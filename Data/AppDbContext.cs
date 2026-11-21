using HomeSense.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeSense.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public virtual DbSet<Device> Devices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasIndex(d => d.MacAddress).IsUnique();
            entity.Property(d => d.MacAddress).HasMaxLength(17).IsRequired();
            entity.Property(d => d.RoomName).HasMaxLength(64).IsRequired();
            entity.Property(d => d.ApiKey).HasMaxLength(128).IsRequired();
        });
    }
}