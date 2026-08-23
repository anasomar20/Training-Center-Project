using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Courses
{
    public class PatchCourseDTO
    {
        [StringLength(150, MinimumLength = 2)]
        public string? Title { get; set; }

        [StringLength(30, MinimumLength = 2)]
        public string? Code { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal? Price { get; set; }

        [RegularExpression("^(Beginner|Intermediate|Advanced)$",
            ErrorMessage = "Level must be Beginner, Intermediate, or Advanced.")]
        public string? Level { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DurationHours must be greater than 0.")]
        public int? DurationHours { get; set; }

        public DateTime? PublishedAt { get; set; }

        [RegularExpression("^(Draft|Published|Archived)$",
            ErrorMessage = "Status must be Draft, Published, or Archived.")]
        public string? Status { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "InstructorId must be a valid id.")]
        public int? InstructorId { get; set; }
    }
}