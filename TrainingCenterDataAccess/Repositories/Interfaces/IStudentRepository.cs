using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterDataAccess.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<PagedResult<Student>> GetAllStudentsAsync(PaginationParams pagination);

        Task<Student?> GetByStudentIdAsync(int id);

        Task<Student?> GetByEmailAsync(string email);

        Task AddStudentAsync(Student student);

        Task UpdateStudentAsync(Student student);

        Task DeleteStudentAsync(Student student);
        //Task GetAllStudentEnrollmentsByStudentID(int Id);
    }
}
