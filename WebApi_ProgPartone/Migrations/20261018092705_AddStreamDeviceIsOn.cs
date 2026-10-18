using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi_ProgPartone.Migrations
{
    /// <inheritdoc />
    public partial class AddStreamDeviceIsOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOn",
                table: "StreamDevice",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOn",
                table: "StreamDevice");
        }
    }
}
