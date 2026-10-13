using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi_ProgPartone.Migrations
{
    /// <inheritdoc />
    public partial class create2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sensorReadings");

            migrationBuilder.AddColumn<string>(
                name: "Device",
                table: "StreamDevice",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Reading",
                table: "StreamDevice",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Device",
                table: "StreamDevice");

            migrationBuilder.DropColumn(
                name: "Reading",
                table: "StreamDevice");

            migrationBuilder.CreateTable(
                name: "sensorReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Device = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reading = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sensorReadings", x => x.Id);
                });
        }
    }
}
