using System.ComponentModel.DataAnnotations;
using CarRentalSystem.Models;

namespace CarRentalSystem.ViewModels
{
    public class UserPanelViewModel
    {
        public Users User { get; set; }
        public List<Rental> Rentals { get; set; }

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "New password must be at least 6 characters long.")]
        public string? NewPassword { get; set; }
    }
}