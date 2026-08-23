using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Enrollments
{
    public class PatchEnrollmentDTO
    {
        public DateTime? CompletionDate { get; set; }

        [Range(0, 100, ErrorMessage = "ProgressPercent must be between 0 and 100.")]
        public decimal? ProgressPercent { get; set; }

        [Range(0, 100, ErrorMessage = "FinalGrade must be between 0 and 100.")]
        public decimal? FinalGrade { get; set; }

        [RegularExpression("^(Active|Completed|Dropped)$",
            ErrorMessage = "Status must be Active, Completed, or Dropped.")]
        public string? Status { get; set; }
    }
}