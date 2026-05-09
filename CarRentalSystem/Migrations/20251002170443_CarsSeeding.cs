using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalSystem.Migrations
{
    /// <inheritdoc />
    public partial class CarsSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[,]
                {
                    { 1, "Porsche", "/images/porsche_718.jpg", "718 Spyder", 500m, "414 hp • 4.0L flat-six • 0-100 km/h 4.4s" },
                    { 2, "Porsche", "/images/porsche_911.jpg", "911 Carrera GTS", 600m, "473 hp • 3.0L twin-turbo • 0-100 km/h 3.4s" },
                    { 3, "Porsche", "/images/porsche_taycan.jpg", "Taycan Turbo S", 700m, "750 hp • Electric • 0-100 km/h 2.8s" },
                    { 4, "Porsche", "/images/porsche_cayenne.jpg", "Cayenne Turbo GT", 550m, "631 hp • 4.0L V8 • 0-100 km/h 3.3s" },
                    { 5, "Porsche", "/images/porsche_panamera.jpg", "Panamera Turbo S", 580m, "620 hp • 4.0L V8 • 0-100 km/h 3.1s" },
                    { 6, "Toyota", "/images/toyota_supra.jpg", "Supra GR", 350m, "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s" },
                    { 7, "Toyota", "/images/toyota_camry.jpg", "Camry Hybrid", 200m, "208 hp • Hybrid • 4.5L/100km" },
                    { 8, "Toyota", "/images/toyota_landcruiser.jpg", "Land Cruiser 300", 400m, "409 hp • 3.5L V6 Twin Turbo • 4WD" },
                    { 9, "Toyota", "/images/toyota_corolla_cross.jpg", "Corolla Cross", 180m, "169 hp • 2.0L I4 • FWD" },
                    { 10, "Toyota", "/images/toyota_bz4x.jpg", "bZ4X EV", 320m, "Electric SUV • Up to 516 km range" },
                    { 11, "BMW", "/images/bmw_m3.jpg", "M3 Competition", 450m, "503 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.8s" },
                    { 12, "BMW", "/images/bmw_m5.jpg", "M5 CS", 650m, "627 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.0s" },
                    { 13, "BMW", "/images/bmw_ix.jpg", "iX M60", 500m, "610 hp • Electric • 0-100 km/h 3.8s" },
                    { 14, "BMW", "/images/bmw_x7.jpg", "X7 M60i", 480m, "523 hp • 4.4L V8 • AWD" },
                    { 15, "BMW", "/images/bmw_z4.jpg", "Z4 Roadster", 370m, "382 hp • 3.0L I6 Turbo • Convertible" },
                    { 16, "Ford", "/images/ford_mustang.jpg", "Mustang GT", 380m, "450 hp • 5.0L V8 • 0-100 km/h 4.2s" },
                    { 17, "Ford", "/images/ford_raptor.jpg", "F-150 Raptor", 420m, "450 hp • 3.5L V6 Twin Turbo • Off-road" },
                    { 18, "Ford", "/images/ford_explorer.jpg", "Explorer ST", 360m, "400 hp • 3.0L V6 Turbo • AWD" },
                    { 19, "Ford", "/images/ford_mach-e.jpg", "Mach-E GT", 390m, "480 hp • Electric SUV • 0-100 km/h 3.8s" },
                    { 20, "Ford", "/images/ford_focus.jpg", "Focus RS", 300m, "350 hp • 2.3L I4 Turbo • AWD" },
                    { 21, "Mercedes", "/images/mercedes_amg_gtr.jpg", "AMG GT R", 620m, "577 hp • 4.0L V8 Biturbo • 0-100 km/h 3.6s" },
                    { 22, "Mercedes", "/images/mercedes_c63.jpg", "C63 AMG S", 580m, "503 hp • 4.0L V8 Biturbo • 0-100 km/h 3.9s" },
                    { 23, "Mercedes", "/images/mercedes_eqs.jpg", "EQS 580 4MATIC", 650m, "516 hp • Electric • 770 km range" },
                    { 24, "Mercedes", "/images/mercedes_gle.jpg", "GLE 63 AMG", 600m, "603 hp • 4.0L V8 Biturbo • AWD" },
                    { 25, "Mercedes", "/images/mercedes_sclass.jpg", "S-Class S580", 700m, "496 hp • 4.0L V8 Mild Hybrid • Luxury Sedan" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 25);
        }
    }
}
