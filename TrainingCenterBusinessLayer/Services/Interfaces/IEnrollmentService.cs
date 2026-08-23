using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterBusinessLayer.DTOs.Enrollments;
using TrainingCenterDataAccess.Entities;

using TrainingCenterDataAccess.Common;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedResult<EnrollmentsDTO>> GetAllEnrollmentsAsync(PaginationParams pagination);

        Task<EnrollmentsDTO?> GetEnrollmentByIdAsync(int id);

        Task AddEnrollmentAsync(CreateEnrollmentDTO dto, bool isCallerAdmin);
        Task<bool> UpdateEnrollmentAsync(int id, UpdateEnrollmentDTO dto, bool isCallerAdmin);
        Task<bool> PatchEnrollmentAsync(int id, PatchEnrollmentDTO dto, bool isCallerAdmin);

        Task<bool> DeleteEnrollmentAsync(int id);

        Task<List<EnrollmentsDTO>> GetEnrollmentsByStudentIdAsync(int studentId);
    }
}
