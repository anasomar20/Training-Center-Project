using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Repositories;
using TrainingCenterDataAccess.Entities;
using TrainingCenterBusinessLayer.DTOs.Students;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Repositories.Interfaces;
using TrainingCenterBusinessLayer.Exceptions;

namespace TrainingCenterBusinessLayer.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<StudentDTO>> GetAllStudentsAsync(PaginationParams pagination)
        {
            var students = await _studentRepository.GetAllStudentsAsync(pagination);
            var mappedItems = _mapper.Map<List<StudentDTO>>(students.Items);
            return students.WithItems(mappedItems);
        }
        public async Task<StudentDTO?> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByStudentIdAsync(id);
            return student == null ? null : _mapper.Map<StudentDTO>(student);
        }
        public async Task AddStudentAsync(CreateStudentDTO dto)
        {
            var existing = await _studentRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new DuplicateEmailException(dto.Email);

            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                throw new InvalidDateException("Date of birth cannot be in the future.");

            Student student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth,
                PhoneNumber = dto.Phone,
                Status = "Active",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _studentRepository.AddStudentAsync(student);
        }
        public async Task<bool> UpdateStudentAsync(int id, UpdateStudentDTO dto)
        {
            var student = await _studentRepository.GetByStudentIdAsync(id);

            if (student == null)
                return false;

            if (!string.Equals(student.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existing = await _studentRepository.GetByEmailAsync(dto.Email);
                if (existing != null)
                    throw new DuplicateEmailException(dto.Email);
            }

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Email = dto.Email;
            student.Status = dto.Status;
            student.PhoneNumber = dto.Phone;

            await _studentRepository.UpdateStudentAsync(student);

            return true;
        }

        public async Task<bool> PatchStudentAsync(int id, PatchStudentDTO dto, bool isCallerAdmin)
        {
            var student = await _studentRepository.GetByStudentIdAsync(id);

            if (student == null)
                return false;

            if (dto.Status != null && !isCallerAdmin)
                throw new UnauthorizedAccessException("Only an Admin can change a student's Status.");

            if (dto.Email != null && !string.Equals(student.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existing = await _studentRepository.GetByEmailAsync(dto.Email);
                if (existing != null)
                    throw new DuplicateEmailException(dto.Email);
            }

            if (dto.FirstName != null) student.FirstName = dto.FirstName;
            if (dto.LastName != null) student.LastName = dto.LastName;
            if (dto.Email != null) student.Email = dto.Email;
            if (dto.Phone != null) student.PhoneNumber = dto.Phone;
            if (dto.Status != null) student.Status = dto.Status;

            await _studentRepository.UpdateStudentAsync(student);

            return true;
        }
        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _studentRepository.GetByStudentIdAsync(id);

            if (student == null)
                return false;

            await _studentRepository.DeleteStudentAsync(student);

            return true;
        }
    }
}
