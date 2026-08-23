using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.DTOs.Dashboard
{
    public class DashboardSummaryDTO
    {
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }

        public List<StatusCount> StudentsByStatus { get; set; } = new();
        public List<StatusCount> CoursesByStatus { get; set; } = new();
        public List<StatusCount> EnrollmentsByStatus { get; set; } = new();

        public List<TopCourse> TopEnrolledCourses { get; set; } = new();
    }
}