using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Entities;
using TrainingCenterBusinessLayer.DTOs.Students;

using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResult<StudentDTO>> GetAllStudentsAsync(PaginationParams pagination);

        Task<StudentDTO?> GetStudentByIdAsync(int id);

        Task AddStudentAsync(CreateStudentDTO dto);

        Task<bool> UpdateStudentAsync(int id, UpdateStudentDTO dto);
        Task<bool> PatchStudentAsync(int id, PatchStudentDTO dto, bool isCallerAdmin);
        Task<bool> DeleteStudentAsync(int id);


    }

}
