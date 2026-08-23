using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Data;
using TrainingCenterDataAccess.Entities;
using TrainingCenterDataAccess.Repositories.Interfaces;

namespace TrainingCenterDataAccess.Repositories
{
    public class StudentProfileRepository:IStudentProfileRepository
    {
        private readonly AppDbContext _context;

        public StudentProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<StudentProfile>> GetAllStudentProfilesAsync(PaginationParams pagination)
        {
            var query = _context.StudentProfiles.AsNoTracking().OrderBy(sp => sp.StudentId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<StudentProfile>.Create(items, totalCount, pagination.PageNumber, pagination.PageSize);
        }

        public async Task<StudentProfile?> GetStudentProfileByIdAsync(int id)
        {
            return await _context.StudentProfiles
            .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task AddStudentProfileAsync(StudentProfile studentProfile)
        {
            await _context.StudentProfiles.AddAsync(studentProfile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentProfileAsync(StudentProfile studentProfile)
        {
            _context.StudentProfiles.Update(studentProfile);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentProfileAsync(StudentProfile studentProfile)
        {
            _context.StudentProfiles.Remove(studentProfile);
            await _context.SaveChangesAsync();
        }
    }
}
