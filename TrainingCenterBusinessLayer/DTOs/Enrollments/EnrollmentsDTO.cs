using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterBusinessLayer.DTOs.Enrollments
{
    public class EnrollmentsDTO
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }

        public DateTime? CompletionDate { get; set; }

        public decimal ProgressPercent { get; set; }

        public decimal? FinalGrade { get; set; }

        public string Status { get; set; }

    }
}
