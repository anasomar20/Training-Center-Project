using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterBusinessLayer.DTOs.StudentProfiles;
using TrainingCenterDataAccess.Entities;

using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface IStudentProfileService
    {
        Task<PagedResult<StudentProfileDTO>> GetAllStudentProfilesAsync(PaginationParams pagination);

        Task<StudentProfileDTO?> GetStudentProfileByIdAsync(int id);

        Task AddStudentProfileAsync(CreateStudentProfileDTO studentProfile);
        Task<bool> UpdateStudentProfileAsync(int id, UpdateStudentProfileDTO dto);
        Task<bool> PatchStudentProfileAsync(int id, PatchStudentProfileDTO dto);
        Task<bool> DeleteStudentProfileAsync(int id);
    }
}
