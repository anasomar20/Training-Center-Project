using TrainingCenterBusinessLayer.DTOs.Dashboard;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Repositories.Interfaces;

namespace TrainingCenterBusinessLayer.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummaryDTO> GetSummaryAsync()
        {
            return new DashboardSummaryDTO
            {
                TotalStudents = await _dashboardRepository.GetTotalStudentsAsync(),
                TotalInstructors = await _dashboardRepository.GetTotalInstructorsAsync(),
                TotalCourses = await _dashboardRepository.GetTotalCoursesAsync(),
                TotalEnrollments = await _dashboardRepository.GetTotalEnrollmentsAsync(),

                StudentsByStatus = await _dashboardRepository.GetStudentsByStatusAsync(),
                CoursesByStatus = await _dashboardRepository.GetCoursesByStatusAsync(),
                EnrollmentsByStatus = await _dashboardRepository.GetEnrollmentsByStatusAsync(),

                TopEnrolledCourses = await _dashboardRepository.GetTopEnrolledCoursesAsync(take: 5)
            };
        }
    }
}