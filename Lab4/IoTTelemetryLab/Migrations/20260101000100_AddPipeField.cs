using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace IoTTelemetryLab.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20260101000100_AddPipeField")]
public class AddPipeField : Migration
{
    protected override void Up(MigrationBuilder m) =>
        m.AddColumn<int>(name: "Pipe", table: "Records", type: "INTEGER",
            nullable: false, defaultValue: 0);
    protected override void Down(MigrationBuilder m) =>
        m.DropColumn(name: "Pipe", table: "Records");
    protected override void BuildTargetModel(ModelBuilder b) =>
        MigrationModel.Build(b, true);
}
