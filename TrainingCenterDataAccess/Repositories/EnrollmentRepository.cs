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
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Enrollment>> GetAllEnrollmentsAsync(PaginationParams pagination)
        {
            var query = _context.Enrollments.AsNoTracking().OrderBy(e => e.EnrollmentId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<Enrollment>.Create(items, totalCount, pagination.PageNumber, pagination.PageSize);
        }

        public async Task<Enrollment?> GetByEnrollmentIdAsync(int id)
        {
            return await _context.Enrollments
            .FirstOrDefaultAsync(s => s.EnrollmentId == id);
        }

        public async Task AddEnrollmentAsync(Enrollment Enrollment)
        {
            await _context.Enrollments.AddAsync(Enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEnrollmentAsync(Enrollment Enrollment)
        {
            _context.Enrollments.Update(Enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEnrollmentAsync(Enrollment Enrollment)
        {
            _context.Enrollments.Remove(Enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == studentId)
                .ToListAsync();
        }
    }
}
