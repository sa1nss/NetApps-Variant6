using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace IoTTelemetryLab.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20260101000200_AddUsers")]
public class AddUsers : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable("Users", t => new
        {
            Id = t.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
            UserName = t.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
            PasswordHash = t.Column<string>(type: "TEXT", nullable: false),
            Role = t.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
        }, constraints: t => t.PrimaryKey("PK_Users", x => x.Id));
        m.CreateIndex("IX_Users_UserName", "Users", "UserName", unique: true);
    }
    protected override void Down(MigrationBuilder m) => m.DropTable("Users");
    protected override void BuildTargetModel(ModelBuilder b) => UserMigrationModel.Build(b, false);
}
