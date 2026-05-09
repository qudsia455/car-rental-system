using Microsoft.AspNetCore.Identity;

namespace CarRentalSystem.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
        public string CNIC { get; set; }         
        public string DriverLicense { get; set; }
    }
}
