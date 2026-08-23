using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public  interface ICourseRepository
    {
        Task<PagedResult<Course>> GetAllCoursesAsync(PaginationParams pagination);

        Task<Course?> GetByCourseIdAsync(int id);

        Task<Course?> GetByCodeAsync(string code);

        Task AddCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);

        Task DeleteCourseAsync(Course course);

    }
}
