using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterBusinessLayer.DTOs.Instructors;
using TrainingCenterBusinessLayer.DTOs.Students;
using TrainingCenterDataAccess.Entities;

using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface IInstructorService
    {
        Task<PagedResult<InstructorDTO>> GetAllInstructorsAsync(PaginationParams pagination);

        Task<InstructorDTO?> GetInstructorByIdAsync(int id);

        Task AddInstructorAsync(CreateInstructorDTO dto);

        Task<bool> UpdateInstructorAsync(int id, UpdateInstructorDTO dto);

        Task<bool> PatchInstructorAsync(int id, PatchInstructorDTO dto);
        Task<bool> DeleteInstructorAsync(int id);
    }
}
