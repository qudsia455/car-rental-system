using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.Models
{
    public class Rental
    {
        [Key]
        public int Id { get; set; }  // Primary Key
        public string UserId { get; set; } //Foreign key
        public string? RentalId { get; set; } 

        [Required]
        [StringLength(100)]
        public string CarName { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone must be 11 digits")]
        public string Phone { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        [Required]
        public DateTime RentedDate { get; set; } = DateTime.Now; 

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public int Days { get; set; }

        public bool Returned { get; set; } = false; 
    }
}