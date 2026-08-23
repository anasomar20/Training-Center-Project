using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public interface IInstructorRepository
    {
        Task<PagedResult<Instructor>> GetAllInstructorsAsync(PaginationParams pagination);

        Task<Instructor?> GetByInstructorIdAsync(int id);

        Task<Instructor?> GetByEmailAsync(string email);

        Task AddInstructorAsync(Instructor instructor);

        Task UpdateInstructorAsync(Instructor instructor);

        Task DeleteInstructorAsync(Instructor instructor);
    }
}
