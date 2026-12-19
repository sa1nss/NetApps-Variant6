using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace IoTTelemetryLab.Migrations;
[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder b) => UserMigrationModel.Build(b, true);
}
internal static class MigrationModel
{
    internal static void Build(ModelBuilder b, bool pipe)
    {
        b.HasAnnotation("ProductVersion", "8.0.11");
        b.Entity("IoTTelemetryLab.Models.Device", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            e.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            e.HasKey("Id"); e.ToTable("Devices");
        });
        b.Entity("IoTTelemetryLab.Models.TelemetryRecord", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            e.Property<int>("DeviceId").HasColumnType("INTEGER");
            if (pipe) e.Property<int>("Pipe").HasColumnType("INTEGER");
            e.Property<DateTime>("Timestamp").HasColumnType("TEXT");
            e.Property<double>("Value").HasColumnType("REAL");
            e.HasKey("Id"); e.HasIndex("DeviceId"); e.ToTable("Records");
            e.HasOne("IoTTelemetryLab.Models.Device", "Device").WithMany("Records")
                .HasForeignKey("DeviceId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            e.Navigation("Device");
        });
        b.Entity("IoTTelemetryLab.Models.Device", e => e.Navigation("Records"));
    }
}
