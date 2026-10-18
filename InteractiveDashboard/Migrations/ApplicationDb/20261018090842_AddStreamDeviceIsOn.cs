using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveDashboard.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class AddStreamDeviceIsOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_sensorReadings",
                table: "sensorReadings");

            migrationBuilder.RenameTable(
                name: "sensorReadings",
                newName: "SensorReading");

            migrationBuilder.AddColumn<string>(
                name: "Device",
                table: "StreamDevices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Reading",
                table: "StreamDevices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                table: "SensorReading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_SensorReading",
                table: "SensorReading",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SensorReading",
                table: "SensorReading");

            migrationBuilder.DropColumn(
                name: "Device",
                table: "StreamDevices");

            migrationBuilder.DropColumn(
                name: "Reading",
                table: "StreamDevices");

            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "SensorReading");

            migrationBuilder.RenameTable(
                name: "SensorReading",
                newName: "sensorReadings");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sensorReadings",
                table: "sensorReadings",
                column: "Id");
        }
    }
}
