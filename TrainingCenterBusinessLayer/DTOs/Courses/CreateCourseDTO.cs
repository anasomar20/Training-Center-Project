using System;
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Courses
{
    public class CreateCourseDTO
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string Code { get; set; } = null!;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal Price { get; set; }

        [Required]
        [RegularExpression("^(Beginner|Intermediate|Advanced)$",
            ErrorMessage = "Level must be Beginner, Intermediate, or Advanced.")]
        public string Level { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "DurationHours must be greater than 0.")]
        public int DurationHours { get; set; }

        public DateTime? PublishedAt { get; set; }

        [Required]
        [RegularExpression("^(Draft|Published|Archived)$",
            ErrorMessage = "Status must be Draft, Published, or Archived.")]
        public string Status { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "InstructorId must be a valid id.")]
        public int InstructorId { get; set; }
    }
}
