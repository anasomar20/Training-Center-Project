using System;
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Enrollments
{
    public class UpdateEnrollmentDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a valid id.")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a valid id.")]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; }

        public DateTime? CompletionDate { get; set; }

        [Range(0, 100, ErrorMessage = "ProgressPercent must be between 0 and 100.")]
        public decimal ProgressPercent { get; set; }

        [Range(0, 100, ErrorMessage = "FinalGrade must be between 0 and 100.")]
        public decimal? FinalGrade { get; set; }

        [Required]
        [RegularExpression("^(Active|Completed|Dropped)$",
            ErrorMessage = "Status must be Active, Completed, or Dropped.")]
        public string Status { get; set; } = null!;
    }
}
