using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingCenterBusinessLayer.DTOs.Courses
{
    public class CourseDTO
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;

        public string Code { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string Level { get; set; } = null!;

        public int DurationHours { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? PublishedAt { get; set; }

        public string Status { get; set; } = null!;

        public int InstructorId { get; set; }
    }
}
