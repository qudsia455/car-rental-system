using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public String Email { get; set; }
    }
}
