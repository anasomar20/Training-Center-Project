using TrainingCenterDataAccess.Common;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalStudentsAsync();
        Task<int> GetTotalInstructorsAsync();
        Task<int> GetTotalCoursesAsync();
        Task<int> GetTotalEnrollmentsAsync();

        Task<List<StatusCount>> GetStudentsByStatusAsync();
        Task<List<StatusCount>> GetCoursesByStatusAsync();
        Task<List<StatusCount>> GetEnrollmentsByStatusAsync();

        Task<List<TopCourse>> GetTopEnrolledCoursesAsync(int take);
    }
}