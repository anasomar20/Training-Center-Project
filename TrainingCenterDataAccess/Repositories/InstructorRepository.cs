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
    public class InstructorRepository:IInstructorRepository
    {
        private readonly AppDbContext _context;

        public InstructorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Instructor>> GetAllInstructorsAsync(PaginationParams pagination)
        {
            var query = _context.Instructors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Search))
            {
                var term = pagination.Search.Trim();
                query = query.Where(i =>
                    EF.Functions.Like(i.FirstName, $"%{term}%") ||
                    EF.Functions.Like(i.LastName, $"%{term}%") ||
                    EF.Functions.Like(i.Email, $"%{term}%"));
            }

            query = query.OrderBy(i => i.InstructorId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<Instructor>.Create(items, totalCount, pagination.PageNumber, pagination.PageSize);
        }
        public async Task<Instructor?> GetByInstructorIdAsync(int id)
        {
            return await _context.Instructors
            .FirstOrDefaultAsync(i => i.InstructorId == id);
        }

        public async Task<Instructor?> GetByEmailAsync(string email)
        {
            return await _context.Instructors
            .FirstOrDefaultAsync(i => i.Email == email);
        }

        public async Task AddInstructorAsync(Instructor instructor)
        {
            await _context.Instructors.AddAsync(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateInstructorAsync(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteInstructorAsync(Instructor instructor)
        {
            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
        }


    }
}
