using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace IoTTelemetryLab.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20260101000000_InitialCreate")]
public class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable("Devices", t => new
        {
            Id = t.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
            Name = t.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
        }, constraints: t => t.PrimaryKey("PK_Devices", x => x.Id));
        m.CreateTable("Records", t => new
        {
            Id = t.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
            Value = t.Column<double>(type: "REAL", nullable: false),
            Timestamp = t.Column<DateTime>(type: "TEXT", nullable: false),
            DeviceId = t.Column<int>(type: "INTEGER", nullable: false)
        }, constraints: t =>
        {
            t.PrimaryKey("PK_Records", x => x.Id);
            t.ForeignKey("FK_Records_Devices_DeviceId", x => x.DeviceId,
                "Devices", "Id", onDelete: ReferentialAction.Cascade);
        });
        m.CreateIndex("IX_Records_DeviceId", "Records", "DeviceId");
    }
    protected override void Down(MigrationBuilder m)
    {
        m.DropTable("Records");
        m.DropTable("Devices");
    }
    protected override void BuildTargetModel(ModelBuilder b) =>
        MigrationModel.Build(b, false);
}
