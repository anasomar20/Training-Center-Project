using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Instructors
{
    public class PatchInstructorDTO
    {
        [StringLength(50, MinimumLength = 1)]
        public string? FirstName { get; set; }

        [StringLength(50, MinimumLength = 1)]
        public string? LastName { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary cannot be negative.")]
        public decimal? Salary { get; set; }

        public bool? IsActive { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ManagerId must be a valid id.")]
        public int? ManagerId { get; set; }
    }
}