using Microsoft.EntityFrameworkCore;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Data;
using TrainingCenterDataAccess.Repositories.Interfaces;

namespace TrainingCenterDataAccess.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalStudentsAsync() =>
            await _context.Students.CountAsync();

        public async Task<int> GetTotalInstructorsAsync() =>
            await _context.Instructors.CountAsync();

        public async Task<int> GetTotalCoursesAsync() =>
            await _context.Courses.CountAsync();

        public async Task<int> GetTotalEnrollmentsAsync() =>
            await _context.Enrollments.CountAsync();

        public async Task<List<StatusCount>> GetStudentsByStatusAsync()
        {
            return await _context.Students
                .GroupBy(s => s.Status)
                .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<List<StatusCount>> GetCoursesByStatusAsync()
        {
            return await _context.Courses
                .GroupBy(c => c.Status)
                .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<List<StatusCount>> GetEnrollmentsByStatusAsync()
        {
            return await _context.Enrollments
                .GroupBy(e => e.Status)
                .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<List<TopCourse>> GetTopEnrolledCoursesAsync(int take)
        {
            return await _context.Enrollments
                .GroupBy(e => e.CourseId)
                .Select(g => new
                {
                    CourseId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(take)
                .Join(_context.Courses,
                    x => x.CourseId,
                    c => c.CourseId,
                    (x, c) => new TopCourse
                    {
                        CourseId = c.CourseId,
                        Title = c.Title,
                        EnrollmentCount = x.Count
                    })
                .ToListAsync();
        }
    }
}