using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;
namespace IoTTelemetryLab.Data;
public class AppDbContext : DbContext
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<TelemetryRecord> Records => Set<TelemetryRecord>();
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(e =>
        {
            e.Property(u => u.UserName).IsRequired().HasMaxLength(50);
            e.Property(u => u.Role).IsRequired().HasMaxLength(20);
            e.Property(u => u.Scope).IsRequired().HasMaxLength(200).HasDefaultValue("");
            e.HasIndex(u => u.UserName).IsUnique();
        });
        modelBuilder.Entity<Device>().Property(d => d.Name)
            .IsRequired().HasMaxLength(100);
        modelBuilder.Entity<TelemetryRecord>().HasOne(r => r.Device)
            .WithMany(d => d.Records).HasForeignKey(r => r.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
