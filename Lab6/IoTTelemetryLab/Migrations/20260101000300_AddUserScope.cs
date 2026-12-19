using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace IoTTelemetryLab.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20260101000300_AddUserScope")]
public class AddUserScope : Migration
{
    protected override void Up(MigrationBuilder m) =>
        m.AddColumn<string>("Scope", "Users", type: "TEXT", maxLength: 200, nullable: false, defaultValue: "");
    protected override void Down(MigrationBuilder m) => m.DropColumn("Scope", "Users");
    protected override void BuildTargetModel(ModelBuilder b) => UserMigrationModel.Build(b, true);
}
internal static class UserMigrationModel
{
    internal static void Build(ModelBuilder b, bool scope)
    {
        MigrationModel.Build(b, true);
        b.Entity("IoTTelemetryLab.Models.AppUser", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            e.Property<string>("UserName").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            e.Property<string>("PasswordHash").IsRequired().HasColumnType("TEXT");
            e.Property<string>("Role").IsRequired().HasMaxLength(20).HasColumnType("TEXT");
            if (scope) e.Property<string>("Scope").IsRequired().HasMaxLength(200).HasColumnType("TEXT").HasDefaultValue("");
            e.HasKey("Id"); e.HasIndex("UserName").IsUnique(); e.ToTable("Users");
        });
    }
}
