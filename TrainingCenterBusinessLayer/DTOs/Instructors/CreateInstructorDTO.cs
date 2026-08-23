using System;
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Instructors
{
    public class CreateInstructorDTO
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        public DateOnly HireDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary cannot be negative.")]
        public decimal Salary { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ManagerId must be a valid id.")]
        public int? ManagerId { get; set; }

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; }

    }
}
