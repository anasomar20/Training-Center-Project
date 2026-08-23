using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Students
{
    public class PatchStudentDTO
    {
        [StringLength(50, MinimumLength = 1)]
        public string? FirstName { get; set; }

        [StringLength(50, MinimumLength = 1)]
        public string? LastName { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(30)]
        public string? Phone { get; set; }

        [RegularExpression("^(Active|Suspended|Graduated)$",
            ErrorMessage = "Status must be Active, Suspended, or Graduated.")]
        public string? Status { get; set; }
    }
}