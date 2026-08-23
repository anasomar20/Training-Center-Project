using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<PagedResult<Enrollment>> GetAllEnrollmentsAsync(PaginationParams pagination);

        Task<Enrollment?> GetByEnrollmentIdAsync(int id);

        Task AddEnrollmentAsync(Enrollment Enrollment);

        Task UpdateEnrollmentAsync(Enrollment Enrollment);

        Task DeleteEnrollmentAsync(Enrollment Enrollment);

        Task<List<Enrollment>> GetByStudentIdAsync(int studentId);
    }
}
