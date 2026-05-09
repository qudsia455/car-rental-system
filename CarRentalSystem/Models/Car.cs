using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }  
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Specs { get; set; }
        public decimal Price { get; set; }
    }
}
