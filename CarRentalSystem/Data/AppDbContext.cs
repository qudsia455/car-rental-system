using CarRentalSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Make CNIC unique
            builder.Entity<Users>()
                .HasIndex(u => u.CNIC)
                .IsUnique();

            // Make DriverLicense unique
            builder.Entity<Users>()
                .HasIndex(u => u.DriverLicense)
                .IsUnique();

            // ---- Seed Cars ----
            builder.Entity<Car>().HasData(
       // Porsche
       new Car { Id = 1, Brand = "Porsche", Name = "Porsche 911 GT2 RS", ImageUrl = "/images/Porsche/P1.jpg", Specs = "690 hp • 3.8L Twin-Turbo Flat-6 • 0-100 km/h 2.7s • RWD", Price = 1500 },
       new Car { Id = 2, Brand = "Porsche", Name = "Porsche 918 Spyder", ImageUrl = "/images/Porsche/P2.webp", Specs = "887 hp • Hybrid V8 • 0-100 km/h 2.6s • AWD System", Price = 2000 },
       new Car { Id = 3, Brand = "Porsche", Name = "Porsche Taycan Turbo S", ImageUrl = "/images/Porsche/P3.webp", Specs = "750 hp • Dual-Motor Electric • 0-100 km/h 2.8s • AWD", Price = 1200 },
       new Car { Id = 4, Brand = "Porsche", Name = "Porsche Panamera Turbo S", ImageUrl = "/images/Porsche/P4.webp", Specs = "620 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.1s • AWD", Price = 950 },
       new Car { Id = 5, Brand = "Porsche", Name = "Porsche 911 Turbo S", ImageUrl = "/images/Porsche/P5.webp", Specs = "640 hp • 3.7L Twin Turbo • 0-100 km/h 2.6s • AWD", Price = 1300 },
       new Car { Id = 6, Brand = "Porsche", Name = "Porsche Macan GTS", ImageUrl = "/images/Porsche/P6.jpg", Specs = "434 hp • 2.9L Twin-Turbo V6 • 0-100 km/h 4.5s • AWD", Price = 650 },
       new Car { Id = 7, Brand = "Porsche", Name = "Porsche Cayenne Turbo GT", ImageUrl = "/images/Porsche/P7.webp", Specs = "631 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.3s • AWD", Price = 1000 },
       new Car { Id = 8, Brand = "Porsche", Name = "Porsche 718 Cayman GT4 RS", ImageUrl = "/images/Porsche/P8.webp", Specs = "493 hp • 4.0L Flat-6 • 0-100 km/h 3.4s • RWD • Track Tuned", Price = 900 },
       new Car { Id = 9, Brand = "Porsche", Name = "Porsche Carrera GT", ImageUrl = "/images/Porsche/P9.webp", Specs = "612 hp • 5.7L V10 • 0-100 km/h 3.5s • Manual RWD", Price = 1600 },

       // BMW
       new Car { Id = 10, Brand = "BMW", Name = "BMW M8 Competition", ImageUrl = "/images/BMW/M1.jpg", Specs = "617 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.0s • AWD", Price = 950 },
       new Car { Id = 11, Brand = "BMW", Name = "BMW i8 Roadster", ImageUrl = "/images/BMW/M2.jpg", Specs = "369 hp • Hybrid I3 + Electric • 0-100 km/h 4.4s • AWD", Price = 700 },
       new Car { Id = 12, Brand = "BMW", Name = "BMW M4 CSL", ImageUrl = "/images/BMW/M3.jpg", Specs = "543 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.6s • RWD", Price = 880 },
       new Car { Id = 13, Brand = "BMW", Name = "BMW X6 M Competition", ImageUrl = "/images/BMW/M4.jpg", Specs = "617 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.8s • AWD", Price = 800 },
       new Car { Id = 14, Brand = "BMW", Name = "BMW 7 Series 760i xDrive", ImageUrl = "/images/BMW/M5.jpg", Specs = "536 hp • 4.4L V8 Twin Turbo • Luxury Sedan • AWD", Price = 850 },
       new Car { Id = 15, Brand = "BMW", Name = "BMW i7 M70", ImageUrl = "/images/BMW/M6.webp", Specs = "650 hp • Dual-Motor Electric • 0-100 km/h 3.5s • AWD", Price = 1000 },
       new Car { Id = 16, Brand = "BMW", Name = "BMW Z4 M40i", ImageUrl = "/images/BMW/M7.jpg", Specs = "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s • RWD", Price = 600 },
      new Car { Id = 17, Brand = "BMW", Name = "BMW XM Label Red", ImageUrl = "/images/BMW/M8.webp", Specs = "738 hp • Hybrid V8 • 0-100 km/h 3.7s • AWD • Performance SUV", Price = 1200 },
       new Car { Id = 18, Brand = "BMW", Name = "BMW iX M60", ImageUrl = "/images/BMW/M9.webp", Specs = "610 hp • Electric SUV • 0-100 km/h 3.8s • AWD Drive", Price = 900 },
       new Car { Id = 19, Brand = "BMW", Name = "BMW M3 Touring", ImageUrl = "/images/BMW/M10.webp", Specs = "503 hp • 3.0L I6 Twin Turbo • 0-100 km/h 3.7s • AWD", Price = 750 },
       new Car { Id = 20, Brand = "BMW", Name = "BMW Alpina B7", ImageUrl = "/images/BMW/M11.jpg", Specs = "600 hp • 4.4L V8 Twin Turbo • 0-100 km/h 3.5s • AWD", Price = 950 },

       // Mercedes
       new Car { Id = 21, Brand = "Mercedes", Name = "Mercedes-AMG One", ImageUrl = "/images/Mercedes/B1.jpg", Specs = "1063 hp • Hybrid V6 F1 Tech • 0-100 km/h 2.9s • AWD", Price = 2500 },
       new Car { Id = 22, Brand = "Mercedes", Name = "Mercedes-AMG GT Black Series", ImageUrl = "/images/Mercedes/B2.jpeg", Specs = "720 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.2s • RWD", Price = 1800 },
       new Car { Id = 23, Brand = "Mercedes", Name = "Mercedes EQS 580", ImageUrl = "/images/Mercedes/B3.jpeg", Specs = "516 hp • Dual-Motor Electric • 770 km Range • AWD", Price = 1100 },
       new Car { Id = 24, Brand = "Mercedes", Name = "Mercedes S-Class S680 Maybach", ImageUrl = "/images/Mercedes/B4.jpg", Specs = "621 hp • 6.0L V12 • Ultra Luxury • 0-100 km/h 4.3s", Price = 2000 },
       new Car { Id = 25, Brand = "Mercedes", Name = "Mercedes-AMG E63 S", ImageUrl = "/images/Mercedes/B5.jpg", Specs = "603 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.4s • AWD", Price = 950 },
       new Car { Id = 26, Brand = "Mercedes", Name = "Mercedes-AMG G63", ImageUrl = "/images/Mercedes/B6.jpg", Specs = "577 hp • 4.0L V8 Twin Turbo • 0-100 km/h 4.5s • AWD", Price = 1000 },
       new Car { Id = 27, Brand = "Mercedes", Name = "Mercedes SL63 AMG", ImageUrl = "/images/Mercedes/B7.jpg", Specs = "577 hp • 4.0L V8 • Convertible • 0-100 km/h 3.5s", Price = 980 },
       new Car { Id = 28, Brand = "Mercedes", Name = "Mercedes CLS 53 AMG", ImageUrl = "/images/Mercedes/B8.jpg", Specs = "429 hp • 3.0L I6 Turbo + EQ Boost • 0-100 km/h 4.3s", Price = 750 },
       new Car { Id = 29, Brand = "Mercedes", Name = "Mercedes AMG GT 63 S 4-Door", ImageUrl = "/images/Mercedes/B9.jpg", Specs = "630 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.2s • AWD", Price = 1200 },
       new Car { Id = 30, Brand = "Mercedes", Name = "Mercedes-Maybach GLS 600", ImageUrl = "/images/Mercedes/B10.webp", Specs = "550 hp • 4.0L V8 • Ultra Luxury SUV • AWD Drive", Price = 1500 },
       new Car { Id = 31, Brand = "Mercedes", Name = "Mercedes-AMG C63 S", ImageUrl = "/images/Mercedes/B11.jpg", Specs = "671 hp • Hybrid I4 Turbo • 0-100 km/h 3.4s • AWD", Price = 1000 },
       new Car { Id = 32, Brand = "Mercedes", Name = "Mercedes GLE 63 S Coupe", ImageUrl = "/images/Mercedes/B12.jpg", Specs = "603 hp • 4.0L V8 Twin Turbo • 0-100 km/h 3.7s • AWD", Price = 900 },
       new Car { Id = 33, Brand = "Mercedes", Name = "Mercedes SLR McLaren", ImageUrl = "/images/Mercedes/B13.jpg", Specs = "617 hp • 5.4L Supercharged V8 • 0-100 km/h 3.6s • RWD", Price = 1700 },

       // Ford
       new Car { Id = 34, Brand = "Ford", Name = "Ford GT", ImageUrl = "/images/Ford/F1.jpg", Specs = "660 hp • 3.5L V6 Twin Turbo • 0-100 km/h 3.0s • RWD", Price = 1600 },
       new Car { Id = 35, Brand = "Ford", Name = "Ford Mustang Shelby GT500", ImageUrl = "/images/Ford/F2.jpg", Specs = "760 hp • 5.2L Supercharged V8 • 0-100 km/h 3.3s • RWD", Price = 1000 },
       new Car { Id = 36, Brand = "Ford", Name = "Ford Mustang Mach-E GT", ImageUrl = "/images/Ford/F3.jpg", Specs = "480 hp • Dual-Motor Electric • 0-100 km/h 3.8s • AWD", Price = 700 },
       new Car { Id = 37, Brand = "Ford", Name = "Ford F-150 Raptor R", ImageUrl = "/images/Ford/F4.jpg", Specs = "700 hp • 5.2L Supercharged V8 • 0-100 km/h 3.7s • 4WD", Price = 950 },
       new Car { Id = 38, Brand = "Ford", Name = "Ford Focus RS", ImageUrl = "/images/Ford/F5.jpg", Specs = "350 hp • 2.3L Turbo I4 • 0-100 km/h 4.7s • AWD Hatch", Price = 500 },
       new Car { Id = 39, Brand = "Ford", Name = "Ford Bronco Raptor", ImageUrl = "/images/Ford/F6.jpg", Specs = "418 hp • 3.0L Twin Turbo V6 • 0-100 km/h 5.0s • 4WD", Price = 750 },
       new Car { Id = 40, Brand = "Ford", Name = "Ford Explorer ST", ImageUrl = "/images/Ford/F7.jpg", Specs = "400 hp • 3.0L V6 Turbo • 0-100 km/h 5.5s • AWD SUV", Price = 650 },

       // Toyota
       new Car { Id = 41, Brand = "Toyota", Name = "Toyota GR Supra", ImageUrl = "/images/Toyota/T1.jpg", Specs = "382 hp • 3.0L I6 Turbo • 0-100 km/h 4.1s • RWD", Price = 600 },
       new Car { Id = 42, Brand = "Toyota", Name = "Toyota GR Yaris", ImageUrl = "/images/Toyota/T2.jpg", Specs = "268 hp • 1.6L Turbo I3 • 0-100 km/h 5.5s • AWD Rally", Price = 450 },
       new Car { Id = 43, Brand = "Toyota", Name = "Toyota GR86", ImageUrl = "/images/Toyota/T3.jpg", Specs = "228 hp • 2.4L Flat-4 • 0-100 km/h 6.1s • RWD Coupe", Price = 400 },
       new Car { Id = 44, Brand = "Toyota", Name = "Toyota Land Cruiser 300", ImageUrl = "/images/Toyota/T4.webp", Specs = "409 hp • 3.5L V6 Twin Turbo • 0-100 km/h 6.7s • 4WD", Price = 800 },
       new Car { Id = 45, Brand = "Toyota", Name = "Toyota Century V12", ImageUrl = "/images/Toyota/T5.jpg", Specs = "276 hp • 5.0L V12 • Ultra Luxury • 0-100 km/h 8.5s", Price = 1000 },
       new Car { Id = 46, Brand = "Toyota", Name = "Toyota bZ4X EV", ImageUrl = "/images/Toyota/T6.webp", Specs = "Electric SUV • 516 km Range • Dual Motor • AWD", Price = 600 },
       new Car { Id = 47, Brand = "Toyota", Name = "Toyota Crown Hybrid", ImageUrl = "/images/Toyota/T7.jpg", Specs = "340 hp • 2.4L Turbo Hybrid • 0-100 km/h 5.8s • AWD", Price = 700 },
       new Car { Id = 48, Brand = "Toyota", Name = "Toyota Alphard Executive Lounge", ImageUrl = "/images/Toyota/T8.jpg", Specs = "296 hp • 3.5L V6 • Luxury MPV • 0-100 km/h 7.2s", Price = 900 },
       new Car { Id = 49, Brand = "Toyota", Name = "Toyota Mirai", ImageUrl = "/images/Toyota/T9.webp", Specs = "Electric Hydrogen • 647 km Range • 0-100 km/h 9.0s", Price = 650 },
       new Car { Id = 50, Brand = "Toyota", Name = "Toyota Sequoia TRD Pro", ImageUrl = "/images/Toyota/T10.webp", Specs = "437 hp • 3.5L Hybrid Twin Turbo • 0-100 km/h 5.7s", Price = 750 }
   );

        }
    }
}
