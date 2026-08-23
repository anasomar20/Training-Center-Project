using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Students
{
    public class UpdateStudentDTO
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
        [RegularExpression("^(Active|Suspended|Graduated)$",
            ErrorMessage = "Status must be Active, Suspended, or Graduated.")]
        public string Status { get; set; }

        [Phone]
        [StringLength(30)]
        public string Phone { get; set; }

    }
}
