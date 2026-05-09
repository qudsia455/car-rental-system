using System.Diagnostics;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private static readonly Random _random = new Random();

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }


        [Authorize]
        [HttpPost]
        public IActionResult Book(Rental rental)
        {
            // Check if the logged-in user already has a rented car
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            var hasActiveRental = _context.Rentals.Any(r => r.UserId == userId && !r.Returned);

            if (hasActiveRental)
            {
                TempData["Error"] = "Please return your booked car first.";
                return RedirectToAction("Index");
            }

            // Check if this car is already rented by someone else
            var alreadyRented = _context.Rentals.Any(r =>
                r.CarName == rental.CarName && r.Returned == false);

            if (alreadyRented)
            {
                TempData["Error"] = "This car is already rented and not yet returned!";
                return RedirectToAction("Index");
            }

            // Generate unique RentalId
            string rentalId;
            do
            {
                string prefix = new string(Enumerable.Range(0, 3)
                    .Select(_ => (char)('A' + _random.Next(0, 26)))
                    .ToArray());

                int number = _random.Next(10000, 99999);
                rentalId = $"{prefix}-{number}";
            }
            while (_context.Rentals.Any(r => r.RentalId == rentalId));

            rental.UserId = userId;
            rental.RentalId = rentalId;
            rental.RentedDate = DateTime.Now;
            rental.DueDate = rental.RentedDate.AddDays(rental.Days);
            rental.Returned = false;

            _context.Rentals.Add(rental);
            _context.SaveChanges();

            TempData["Success"] = $"Booking Confirmed! Rental ID: {rental.RentalId}";
            return RedirectToAction("Index");
        }


        [Authorize]
        [HttpPost]
        public IActionResult Return(string rentalId, string phone)
        {
            TempData.Clear();

            if (string.IsNullOrEmpty(rentalId) || string.IsNullOrEmpty(phone))
            {
                TempData["Error"] = "Please check your rental ID and phone number.<br>Try again.";
                return RedirectToAction("Index");
            }

            var rental = _context.Rentals
                .FirstOrDefault(r => r.RentalId == rentalId && r.Phone == phone);

            if (rental == null)
            {
                TempData["Error"] = "Please check your rental ID and phone number.<br>Try again.";
                return RedirectToAction("Index");
            }

            // Prevent returning cars rented by another user
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            if (rental.UserId != userId)
            {
                TempData["Error"] = "You did not rent this car.";
                return RedirectToAction("Index");
            }

            if (rental.Returned)
            {
                TempData["Error"] = "Car is not rented.<br>Please book first.";
                return RedirectToAction("Index");
            }

            rental.Returned = true;
            _context.SaveChanges();

            TempData["Success"] = "Car returned successfully!";
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
