using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalSystem.Migrations
{
    /// <inheritdoc />
    public partial class CarImagesDone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P1.jpg", "Porsche 911 GT2 RS", 1500m, "690 hp • 3.8L Twin-Turbo Flat-6 • 0-100 km/h 2.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P2.webp", "Porsche 918 Spyder", 2000m, "887 hp • Hybrid V8 • 0-100 km/h 2.6s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P3.webp", "Porsche Taycan Turbo S", 1200m, "750 hp • Electric • 0-100 km/h 2.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P4.webp", "Porsche Panamera Turbo S", 950m, "620 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P5.webp", "Porsche 911 Turbo S", 1300m, "640 hp • 3.7L Twin Turbo • 0-100 km/h 2.6s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P6.jpg", "Porsche Macan GTS", 650m, "434 hp • 2.9L Twin-Turbo V6 • 0-100 km/h 4.5s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P7.webp", "Porsche Cayenne Turbo GT", 1000m, "631 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.3s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P8.webp", "Porsche 718 Cayman GT4 RS", 900m, "493 hp • 4.0L Flat-6 • 0-100 km/h 3.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Porsche/P9.webp", "Porsche Carrera GT", 1600m, "612 hp • 5.7L V10 • 0-100 km/h 3.5s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M1.jpg", "BMW M8 Competition", 950m, "617 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.0s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M2.jpg", "BMW i8 Roadster", 700m, "369 hp • Hybrid • 0-100 km/h 4.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M3.jpg", "BMW M4 CSL", 880m, "543 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.6s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M4.jpg", "BMW X6 M Competition", 800m, "617 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M5.jpg", "BMW 7 Series 760i xDrive", 850m, "536 hp • 4.4L V8 • Luxury Sedan" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/BMW/M6.webp", "BMW i7 M70", 1000m, "650 hp • Electric Luxury • 0-100 km/h 3.5s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/BMW/M7.jpg", "BMW Z4 M40i", 600m, "382 hp • 3.0L I6 Turbo • Convertible" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/BMW/M8.webp", "BMW XM Label Red", 1200m, "738 hp • Hybrid V8 • 0-100 km/h 3.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/BMW/M9.avif", "BMW iX M60", 900m, "610 hp • Electric SUV • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/BMW/M10.avif", "BMW M3 Touring", 750m, "503 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/BMW/M11.jpg", "BMW Alpina B7", 950m, "600 hp • 4.4L V8 Twin Turbo • Luxury Sedan" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/Mercedes/B1.jpg", "Mercedes-AMG One", 2500m, "1063 hp • Hybrid V6 F1 Tech • 0-100 km/h 2.9s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/Mercedes/B2.jpeg", "Mercedes-AMG GT Black Series", 1800m, "720 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/Mercedes/B3.jpeg", "Mercedes EQS 580", 1100m, "516 hp • Electric Luxury • 770 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/Mercedes/B4.jpg", "Mercedes S-Class S680 Maybach", 2000m, "621 hp • 6.0L V12 • Ultra Luxury" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Mercedes/B5.jpg", "Mercedes-AMG E63 S", 950m, "603 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Mercedes/B6.jpg", "Mercedes-AMG G63", 1000m, "577 hp • 4.0L V8 Twin Turbo • 0-100 km/h 4.5s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Mercedes/B7.jpg", "Mercedes SL63 AMG", 980m, "577 hp • 4.0L V8 • Convertible • 0-100 km/h 3.5s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Mercedes/B8.jpg", "Mercedes CLS 53 AMG", 750m, "429 hp • 3.0L I6 Turbo + EQ Boost • 0-100 km/h 4.3s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/Mercedes/B9.jpg", "Mercedes AMG GT 63 S 4-Door", 1200m, "630 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.2s" });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[,]
                {
                    { 30, "Mercedes", "/images/Mercedes/B10.avif", "Mercedes-Maybach GLS 600", 1500m, "550 hp • 4.0L V8 • Ultra Luxury SUV" },
                    { 31, "Mercedes", "/images/Mercedes/B11.jpg", "Mercedes-AMG C63 S E-Performance", 1000m, "671 hp • Hybrid I4 Turbo • 0-100 km/h 3.4s" },
                    { 32, "Mercedes", "/images/Mercedes/B12.jpg", "Mercedes GLE 63 S Coupe", 900m, "603 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.7s" },
                    { 33, "Mercedes", "/images/Mercedes/B13.jpg", "Mercedes SLR McLaren", 1700m, "617 hp • 5.4L Supercharged V8 • 0-100 km/h 3.6s" },
                    { 34, "Ford", "/images/Ford/F1.jpg", "Ford GT", 1600m, "660 hp • 3.5L V6 Twin Turbo • 0-100 km/h 3.0s" },
                    { 35, "Ford", "/images/Ford/F2.jpg", "Ford Mustang Shelby GT500", 1000m, "760 hp • 5.2L Supercharged V8 • 0-100 km/h 3.3s" },
                    { 36, "Ford", "/images/Ford/F3.jpg", "Ford Mustang Mach-E GT", 700m, "480 hp • Electric SUV • 0-100 km/h 3.8s" },
                    { 37, "Ford", "/images/Ford/F4.jpg", "Ford F-150 Raptor R", 950m, "700 hp • 5.2L Supercharged V8 • Off-road Beast" },
                    { 38, "Ford", "/images/Ford/F5.jpg", "Ford Focus RS", 500m, "350 hp • 2.3L Turbo I4 • AWD Hot Hatch" },
                    { 39, "Ford", "/images/Ford/F6.jpg", "Ford Bronco Raptor", 750m, "418 hp • 3.0L Twin Turbo V6 • Off-road SUV" },
                    { 40, "Ford", "/images/Ford/F7.jpg", "Ford Explorer ST", 650m, "400 hp • 3.0L V6 Turbo • AWD" },
                    { 41, "Toyota", "/images/Toyota/T1.jpg", "Toyota GR Supra", 600m, "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s" },
                    { 42, "Toyota", "/images/Toyota/T2.jpg", "Toyota GR Yaris", 450m, "268 hp • 1.6L Turbo I3 • 0-100 km/h 5.5s" },
                    { 43, "Toyota", "/images/Toyota/T3.jpg", "Toyota GR86", 400m, "228 hp • 2.4L Flat-4 • 0-100 km/h 6.1s" },
                    { 44, "Toyota", "/images/Toyota/T4.webp", "Toyota Land Cruiser 300", 800m, "409 hp • 3.5L V6 Twin Turbo • 4WD" },
                    { 45, "Toyota", "/images/Toyota/T5.jpg", "Toyota Century V12", 1000m, "276 hp • 5.0L V12 • Ultra Luxury Sedan" },
                    { 46, "Toyota", "/images/Toyota/T6.webp", "Toyota bZ4X EV", 600m, "Electric SUV • 516 km Range" },
                    { 47, "Toyota", "/images/Toyota/T7.jpg", "Toyota Crown Hybrid", 700m, "340 hp • 2.4L Turbo Hybrid • AWD" },
                    { 48, "Toyota", "/images/Toyota/T8.jpg", "Toyota Alphard Executive Lounge", 900m, "296 hp • 3.5L V6 • Luxury MPV" },
                    { 49, "Toyota", "/images/Toyota/T9.webp", "Toyota Mirai", 650m, "Electric Hydrogen • 647 km Range" },
                    { 50, "Toyota", "/images/Toyota/T10.webp", "Toyota Sequoia TRD Pro", 750m, "437 hp • 3.5L Hybrid Twin Turbo • 4WD" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/cards2.jpg", "Porsche 911 Carrera S", 900m, "443 hp • 3.0L twin-turbo • 0-100 km/h 3.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mac.jpg", "Porsche 911 Turbo", 1200m, "572 hp • 3.8L twin-turbo • 0-100 km/h 2.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_718_cayman_gt4_1920x1080.jpg", "Porsche 718 Cayman GT4", 850m, "414 hp • 4.0L flat-six • 0-100 km/h 4.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_taycan_4s_1920x1080.jpg", "Porsche Taycan 4S", 1000m, "522 hp • Electric • 0-100 km/h 4.0s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_panamera_gts_1920x1080.jpg", "Porsche Panamera GTS", 950m, "473 hp • 4.0L V8 • 0-100 km/h 3.9s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_macan_turbo_1920x1080.jpg", "Porsche Macan Turbo", 800m, "434 hp • 2.9L twin-turbo V6 • 0-100 km/h 4.3s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_cayenne_s_ehybrid_1920x1080.jpg", "Porsche Cayenne S E-Hybrid", 900m, "455 hp • 3.0L V6 + electric • 0-100 km/h 4.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_718_boxster_t_1920x1080.jpg", "Porsche 718 Boxster T", 700m, "300 hp • 2.0L turbo • 0-100 km/h 5.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_911_gt3_rs_1920x1080.jpg", "Porsche 911 GT3 RS", 1300m, "518 hp • 4.0L naturally aspirated • 0-100 km/h 3.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_supra.jpg", "Supra GR", 350m, "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_camry.jpg", "Camry Hybrid", 200m, "208 hp • Hybrid • 4.5L/100km" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_landcruiser.jpg", "Land Cruiser 300", 400m, "409 hp • 3.5L V6 Twin Turbo • 4WD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_corolla_cross.jpg", "Corolla Cross", 180m, "169 hp • 2.0L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_bz4x.jpg", "bZ4X EV", 320m, "Electric SUV • Up to 516 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/bmw_m3.jpg", "M3 Competition", 450m, "503 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/bmw_m5.jpg", "M5 CS", 650m, "627 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.0s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/bmw_ix.jpg", "iX M60", 500m, "610 hp • Electric • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/bmw_x7.jpg", "X7 M60i", 480m, "523 hp • 4.4L V8 • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/bmw_z4.jpg", "Z4 Roadster", 370m, "382 hp • 3.0L I6 Turbo • Convertible" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_mustang.jpg", "Mustang GT", 380m, "450 hp • 5.0L V8 • 0-100 km/h 4.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_raptor.jpg", "F-150 Raptor", 420m, "450 hp • 3.5L V6 Twin Turbo • Off-road" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_explorer.jpg", "Explorer ST", 360m, "400 hp • 3.0L V6 Turbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_mach-e.jpg", "Mach-E GT", 390m, "480 hp • Electric SUV • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_focus.jpg", "Focus RS", 300m, "350 hp • 2.3L I4 Turbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mercedes_amg_gtr.jpg", "AMG GT R", 620m, "577 hp • 4.0L V8 Biturbo • 0-100 km/h 3.6s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mercedes_c63.jpg", "C63 AMG S", 580m, "503 hp • 4.0L V8 Biturbo • 0-100 km/h 3.9s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mercedes_eqs.jpg", "EQS 580 4MATIC", 650m, "516 hp • Electric • 770 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mercedes_gle.jpg", "GLE 63 AMG", 600m, "603 hp • 4.0L V8 Biturbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/mercedes_sclass.jpg", "S-Class S580", 700m, "496 hp • 4.0L V8 Mild Hybrid • Luxury Sedan" });
        }
    }
}
