using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Full name is required")]
        [RegularExpression(@"^[a-zA-Z\s]{2,50}$",
        ErrorMessage = "Full name must contain only letters and spaces")]
        public String Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public String Email { get; set; }

        [Required(ErrorMessage = "ID card number is required")]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "Invalid CNIC format (e.g., 12345-1234567-1)")]
        public String CNIC { get; set; }

        [Required(ErrorMessage = "Driver's Lisence is required")]
        [RegularExpression(@"^[A-Z0-9-]{6,20}$",
        ErrorMessage = "Invalid license format (letters, numbers, dashes allowed, 6–20 chars)")]
        public String DriverLicense { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(40, MinimumLength =8 , ErrorMessage ="Password must be min 8 characters and max 40")]
        [DataType(DataType.Password)]
        public String Password { get; set; }

        [Required(ErrorMessage = "Confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public String ConfirmPassword { get; set; }
    }
}
