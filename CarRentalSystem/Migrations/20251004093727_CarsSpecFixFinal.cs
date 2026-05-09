using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentalSystem.Migrations
{
    /// <inheritdoc />
    public partial class CarsSpecFixFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                column: "Specs",
                value: "493 hp • 4.0L Flat-6 • 0-100 km/h 3.4s • RWD • Track Tuned");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                column: "Specs",
                value: "738 hp • Hybrid V8 • 0-100 km/h 3.7s • AWD • Performance SUV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                column: "Specs",
                value: "493 hp • 4.0L Flat-6 • 0-100 km/h 3.4s • RWD");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                column: "Specs",
                value: "738 hp • Hybrid V8 • 0-100 km/h 3.7s • AWD");
        }
    }
}
