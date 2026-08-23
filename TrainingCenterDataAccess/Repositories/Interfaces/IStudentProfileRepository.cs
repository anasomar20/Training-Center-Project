using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public interface IStudentProfileRepository
    {
        Task<PagedResult<StudentProfile>> GetAllStudentProfilesAsync(PaginationParams pagination);

        Task<StudentProfile?> GetStudentProfileByIdAsync(int id);

        Task AddStudentProfileAsync(StudentProfile studentProfile);

        Task UpdateStudentProfileAsync(StudentProfile studentProfile);

        Task DeleteStudentProfileAsync(StudentProfile studentProfile);
    }
}
