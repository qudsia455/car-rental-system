using CarRentalSystem.Data;
using Microsoft.AspNetCore.Mvc;
using CarRentalSystem.Models;
using System.Linq;

public class CarsController : Controller
{
    private readonly AppDbContext _context;

    public CarsController(AppDbContext context)
    {
        _context = context;
    }

    // Full page (optional)
    public IActionResult Index()
    {
        return View();
    }

    // Partial view for a brand
    public IActionResult GetByBrand(string brand)
    {
        var cars = _context.Cars
                           .Where(c => c.Brand == brand)
                           .ToList();

        ViewBag.Rentals = _context.Rentals.ToList(); 

        return PartialView("_CarsPartial", cars);
    }

}
