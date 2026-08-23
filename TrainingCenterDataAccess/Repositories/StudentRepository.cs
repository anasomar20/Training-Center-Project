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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TrainingCenterDataAccess.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context) 
        {
            _context = context;
        }

        public async Task<PagedResult<Student>> GetAllStudentsAsync(PaginationParams pagination)
        {
            var query = _context.Students.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Search))
            {
                var term = pagination.Search.Trim();
                query = query.Where(s =>
                    EF.Functions.Like(s.FirstName, $"%{term}%") ||
                    EF.Functions.Like(s.LastName, $"%{term}%") ||
                    EF.Functions.Like(s.Email, $"%{term}%") ||
                    (s.PhoneNumber != null && EF.Functions.Like(s.PhoneNumber, $"%{term}%")));
            }

            query = query.OrderBy(s => s.StudentId);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<Student>.Create(items, totalCount, pagination.PageNumber, pagination.PageSize);
        }

        public async Task<Student?> GetByStudentIdAsync(int id)
        {
            return await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _context.Students
            .FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        //public Task GetAllStudentEnrollmentsByStudentID(int Id)
        //{
            
        //}
    }
}
