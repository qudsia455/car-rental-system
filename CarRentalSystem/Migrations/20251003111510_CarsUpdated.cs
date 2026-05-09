using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalSystem.Migrations
{
    /// <inheritdoc />
    public partial class CarsUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_911_carrera_s_1920x1080.jpg", "Porsche 911 Carrera S", 900m, "443 hp • 3.0L twin-turbo • 0-100 km/h 3.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/porsche_911_turbo_1920x1080.jpg", "Porsche 911 Turbo", 1200m, "572 hp • 3.8L twin-turbo • 0-100 km/h 2.7s" });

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
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Porsche", "https://yourcdn.com/images/porsche_macan_turbo_1920x1080.jpg", "Porsche Macan Turbo", 800m, "434 hp • 2.9L twin-turbo V6 • 0-100 km/h 4.3s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Porsche", "https://yourcdn.com/images/porsche_cayenne_s_ehybrid_1920x1080.jpg", "Porsche Cayenne S E-Hybrid", 900m, "455 hp • 3.0L V6 + electric • 0-100 km/h 4.7s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Porsche", "https://yourcdn.com/images/porsche_718_boxster_t_1920x1080.jpg", "Porsche 718 Boxster T", 700m, "300 hp • 2.0L turbo • 0-100 km/h 5.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Porsche", "https://yourcdn.com/images/porsche_911_gt3_rs_1920x1080.jpg", "Porsche 911 GT3 RS", 1300m, "518 hp • 4.0L naturally aspirated • 0-100 km/h 3.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "https://yourcdn.com/images/toyota_supra_rz_1920x1080.jpg", "Toyota Supra RZ", 500m, "382 hp • 3.0L turbo I6 • 0-100 km/h 4.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_camry_xse_hybrid_1920x1080.jpg", "Toyota Camry XSE Hybrid", 300m, "208 hp • Hybrid • 4.9L/100km" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_land_cruiser_prado_1920x1080.jpg", "Toyota Land Cruiser Prado", 400m, "271 hp • 2.8L diesel • 4WD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_corolla_altis_1920x1080.jpg", "Toyota Corolla Altis", 250m, "169 hp • 2.0L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_rav4_hybrid_1920x1080.jpg", "Toyota RAV4 Hybrid", 350m, "219 hp • Hybrid • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_highlander_1920x1080.jpg", "Toyota Highlander", 380m, "295 hp • 2.4L turbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_bz4x_1920x1080.jpg", "Toyota bZ4X", 450m, "Electric SUV • ~500 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_chr_1920x1080.jpg", "Toyota CH-R", 280m, "179 hp • 2.0L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_corolla_cross_1920x1080.jpg", "Toyota Corolla Cross", 260m, "169 hp • 2.0L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_vios_gr_sport_1920x1080.jpg", "Toyota Vios GR-Sport", 200m, "122 hp • 1.5L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "https://yourcdn.com/images/toyota_land_cruiser_300_1920x1080.jpg", "Toyota Land Cruiser 300", 420m, "409 hp • 3.5L V6 Twin Turbo • 4WD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "https://yourcdn.com/images/bmw_m3_cs_1920x1080.jpg", "BMW M3 CS", 750m, "543 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "https://yourcdn.com/images/bmw_m5_competition_1920x1080.jpg", "BMW M5 Competition", 900m, "617 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "https://yourcdn.com/images/bmw_i4_m50_1920x1080.jpg", "BMW i4 M50", 680m, "536 hp • Electric • 0-100 km/h 3.9s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "https://yourcdn.com/images/bmw_x5_m_1920x1080.jpg", "BMW X5 M", 800m, "600 hp • 4.4L V8 • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "https://yourcdn.com/images/bmw_z4_m40i_1920x1080.jpg", "BMW Z4 M40i", 600m, "382 hp • 3.0L I6 Turbo • Convertible" });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[,]
                {
                    { 26, "BMW", "https://yourcdn.com/images/bmw_330i_1920x1080.jpg", "BMW 330i", 400m, "255 hp • 2.0L I4 Turbo • 0-100 km/h 5.8s" },
                    { 27, "BMW", "https://yourcdn.com/images/bmw_x3_m40i_1920x1080.jpg", "BMW X3 M40i", 550m, "382 hp • 3.0L I6 Turbo • AWD" },
                    { 28, "Mercedes", "https://yourcdn.com/images/mercedes_amg_a45_s_1920x1080.jpg", "Mercedes AMG A45 S", 650m, "421 hp • 2.0L I4 Turbo • AWD" },
                    { 29, "Mercedes", "https://yourcdn.com/images/mercedes_c63_amg_1920x1080.jpg", "Mercedes C63 AMG", 850m, "503 hp • 4.0L V8 Biturbo • 0-100 km/h 3.9s" },
                    { 30, "Mercedes", "https://yourcdn.com/images/mercedes_e63_s_amg_1920x1080.jpg", "Mercedes E63 S AMG", 950m, "603 hp • 4.0L V8 Biturbo • AWD" },
                    { 31, "Mercedes", "https://yourcdn.com/images/mercedes_s63_amg_1920x1080.jpg", "Mercedes S63 AMG", 1000m, "603 hp • 4.0L V8 Biturbo • Luxury Sedan" },
                    { 32, "Mercedes", "https://yourcdn.com/images/mercedes_amg_gt_63_s_1920x1080.jpg", "Mercedes AMG GT 63 S", 1100m, "630 hp • 4.0L V8 Biturbo • 0-100 km/h 3.2s" },
                    { 33, "Mercedes", "https://yourcdn.com/images/mercedes_gle_53_amg_1920x1080.jpg", "Mercedes GLE 53 AMG", 750m, "429 hp • 3.0L I6 Mild Hybrid • AWD" },
                    { 34, "Mercedes", "https://yourcdn.com/images/mercedes_glc_63_amg_1920x1080.jpg", "Mercedes GLC 63 AMG", 800m, "503 hp • 4.0L V8 Biturbo • AWD" },
                    { 35, "Mercedes", "https://yourcdn.com/images/mercedes_eqs_amg_1920x1080.jpg", "Mercedes EQS AMG", 1200m, "751 hp • Electric • ~660 km range" },
                    { 36, "Mercedes", "https://yourcdn.com/images/mercedes_cls_53_amg_1920x1080.jpg", "Mercedes CLS 53 AMG", 700m, "429 hp • 3.0L I6 Biturbo • AWD" },
                    { 37, "Mercedes", "https://yourcdn.com/images/mercedes_g_63_amg_1920x1080.jpg", "Mercedes G 63 AMG", 900m, "577 hp • 4.0L V8 Biturbo • 0-100 km/h 4.5s" },
                    { 38, "Mercedes", "https://yourcdn.com/images/mercedes_s_580_4matic_1920x1080.jpg", "Mercedes S 580 4MATIC", 1000m, "496 hp • 4.0L V8 Mild Hybrid • Luxury Sedan" },
                    { 39, "Mercedes", "https://yourcdn.com/images/mercedes_gle_63_s_1920x1080.jpg", "Mercedes GLE 63 S", 950m, "603 hp • 4.0L V8 Biturbo • AWD" },
                    { 40, "Ford", "https://yourcdn.com/images/ford_mustang_mach1_1920x1080.jpg", "Ford Mustang Mach 1", 600m, "480 hp • 5.0L V8 • 0-100 km/h 4.3s" },
                    { 41, "Ford", "https://yourcdn.com/images/ford_mustang_shelby_gt500_1920x1080.jpg", "Ford Mustang Shelby GT500", 1000m, "760 hp • 5.2L supercharged V8 • 0-100 km/h 3.4s" },
                    { 42, "Ford", "https://yourcdn.com/images/ford_f150_raptor_1920x1080.jpg", "Ford F-150 Raptor", 500m, "450 hp • 3.5L V6 Twin Turbo • Off-road" },
                    { 43, "Ford", "https://yourcdn.com/images/ford_explorer_st_1920x1080.jpg", "Ford Explorer ST", 450m, "400 hp • 3.0L V6 Turbo • AWD" },
                    { 44, "Ford", "https://yourcdn.com/images/ford_bronco_raptor_1920x1080.jpg", "Ford Bronco Raptor", 550m, "418 hp • 3.0L V6 EcoBoost • 4WD" },
                    { 45, "Ford", "https://yourcdn.com/images/ford_mustang_ecoboost_1920x1080.jpg", "Ford Mustang EcoBoost", 400m, "310 hp • 2.3L I4 Turbo • 0-100 km/h 5.5s" },
                    { 46, "Ford", "https://yourcdn.com/images/ford_focus_st_1920x1080.jpg", "Ford Focus ST", 350m, "280 hp • 2.3L I4 Turbo • FWD" },
                    { 47, "Ford", "https://yourcdn.com/images/ford_mustang_dark_horse_1920x1080.jpg", "Ford Mustang Dark Horse", 800m, "500 hp • 5.0L V8 • 0-100 km/h 3.9s" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 29);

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

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/porsche_718.jpg", "718 Spyder", 500m, "414 hp • 4.0L flat-six • 0-100 km/h 4.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/porsche_911.jpg", "911 Carrera GTS", 600m, "473 hp • 3.0L twin-turbo • 0-100 km/h 3.4s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/porsche_taycan.jpg", "Taycan Turbo S", 700m, "750 hp • Electric • 0-100 km/h 2.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/porsche_cayenne.jpg", "Cayenne Turbo GT", 550m, "631 hp • 4.0L V8 • 0-100 km/h 3.3s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/porsche_panamera.jpg", "Panamera Turbo S", 580m, "620 hp • 4.0L V8 • 0-100 km/h 3.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_supra.jpg", "Supra GR", 350m, "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_camry.jpg", "Camry Hybrid", 200m, "208 hp • Hybrid • 4.5L/100km" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_landcruiser.jpg", "Land Cruiser 300", 400m, "409 hp • 3.5L V6 Twin Turbo • 4WD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Toyota", "/images/toyota_corolla_cross.jpg", "Corolla Cross", 180m, "169 hp • 2.0L I4 • FWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "/images/toyota_bz4x.jpg", "bZ4X EV", 320m, "Electric SUV • Up to 516 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/bmw_m3.jpg", "M3 Competition", 450m, "503 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/bmw_m5.jpg", "M5 CS", 650m, "627 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.0s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/bmw_ix.jpg", "iX M60", 500m, "610 hp • Electric • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/bmw_x7.jpg", "X7 M60i", 480m, "523 hp • 4.4L V8 • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "BMW", "/images/bmw_z4.jpg", "Z4 Roadster", 370m, "382 hp • 3.0L I6 Turbo • Convertible" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_mustang.jpg", "Mustang GT", 380m, "450 hp • 5.0L V8 • 0-100 km/h 4.2s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_raptor.jpg", "F-150 Raptor", 420m, "450 hp • 3.5L V6 Twin Turbo • Off-road" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_explorer.jpg", "Explorer ST", 360m, "400 hp • 3.0L V6 Turbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_mach-e.jpg", "Mach-E GT", 390m, "480 hp • Electric SUV • 0-100 km/h 3.8s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Ford", "/images/ford_focus.jpg", "Focus RS", 300m, "350 hp • 2.3L I4 Turbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/mercedes_amg_gtr.jpg", "AMG GT R", 620m, "577 hp • 4.0L V8 Biturbo • 0-100 km/h 3.6s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/mercedes_c63.jpg", "C63 AMG S", 580m, "503 hp • 4.0L V8 Biturbo • 0-100 km/h 3.9s" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/mercedes_eqs.jpg", "EQS 580 4MATIC", 650m, "516 hp • Electric • 770 km range" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/mercedes_gle.jpg", "GLE 63 AMG", 600m, "603 hp • 4.0L V8 Biturbo • AWD" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Brand", "ImageUrl", "Name", "Price", "Specs" },
                values: new object[] { "Mercedes", "/images/mercedes_sclass.jpg", "S-Class S580", 700m, "496 hp • 4.0L V8 Mild Hybrid • Luxury Sedan" });
        }
    }
}
