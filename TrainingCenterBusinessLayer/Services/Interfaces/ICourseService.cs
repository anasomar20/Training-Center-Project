using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterBusinessLayer.DTOs.Courses;
using TrainingCenterDataAccess.Entities;

using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<CourseDTO>> GetAllCoursesAsync(PaginationParams pagination);

        Task<CourseDTO?> GetCourseByIdAsync(int id);

        Task AddCourseAsync(CreateCourseDTO dto);

        Task<bool> UpdateCourseAsync(int id, UpdateCourseDTO dto);

        Task<bool> PatchCourseAsync(int id, PatchCourseDTO dto);
        Task<bool> DeleteCourseAsync(int id);
    }
}
