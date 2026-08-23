using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.Instructors;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;
using TrainingCenterDataAccess.Repositories;
using TrainingCenterDataAccess.Repositories.Interfaces;
using TrainingCenterBusinessLayer.Exceptions;

namespace TrainingCenterBusinessLayer.Services
{
    public class InstructorService:IInstructorService
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public InstructorService(IInstructorRepository instructorRepository, IMapper mapper)
        {
            _instructorRepository = instructorRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<InstructorDTO>> GetAllInstructorsAsync(PaginationParams pagination)
        {
            var instructors = await _instructorRepository.GetAllInstructorsAsync(pagination);
            var mappedItems = _mapper.Map<List<InstructorDTO>>(instructors.Items);
            return instructors.WithItems(mappedItems);
        }
        public async Task<InstructorDTO?> GetInstructorByIdAsync(int id)
        {
            var instructor = await _instructorRepository.GetByInstructorIdAsync(id);
            return instructor == null ? null : _mapper.Map<InstructorDTO>(instructor);
        }
        public async Task AddInstructorAsync(CreateInstructorDTO dto)
        {
            var existingEmail = await _instructorRepository.GetByEmailAsync(dto.Email);
            if (existingEmail != null)
                throw new DuplicateEmailException(dto.Email);

            if (dto.HireDate > DateOnly.FromDateTime(DateTime.Today))
                throw new InvalidDateException("Hire date cannot be in the future.");

            if (dto.ManagerId.HasValue)
            {
                var manager = await _instructorRepository.GetByInstructorIdAsync(dto.ManagerId.Value);
                if (manager == null)
                    throw new InvalidReferenceException("Manager (Instructor)", dto.ManagerId.Value);
            }

            Instructor instructor = new Instructor
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Salary = dto.Salary,
                ManagerId = dto.ManagerId,
                HireDate = dto.HireDate,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _instructorRepository.AddInstructorAsync(instructor);
        }

        public async Task<bool> UpdateInstructorAsync(int id, UpdateInstructorDTO dto)
        {
            var instructor = await _instructorRepository.GetByInstructorIdAsync(id);

            if (instructor == null)
                return false;

            if (!string.Equals(instructor.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmail = await _instructorRepository.GetByEmailAsync(dto.Email);
                if (existingEmail != null)
                    throw new DuplicateEmailException(dto.Email);
            }

            if (dto.ManagerId.HasValue)
            {
                var manager = await _instructorRepository.GetByInstructorIdAsync(dto.ManagerId.Value);
                if (manager == null)
                    throw new InvalidReferenceException("Manager (Instructor)", dto.ManagerId.Value);
            }

            instructor.FirstName = dto.FirstName;
            instructor.LastName = dto.LastName;
            instructor.Email = dto.Email;
            instructor.Salary = dto.Salary;
            instructor.IsActive = dto.IsActive;
            instructor.ManagerId = dto.ManagerId;

            await _instructorRepository.UpdateInstructorAsync(instructor);

            return true;
        }

        public async Task<bool> PatchInstructorAsync(int id, PatchInstructorDTO dto)
        {
            var instructor = await _instructorRepository.GetByInstructorIdAsync(id);

            if (instructor == null)
                return false;

            if (dto.Email != null && !string.Equals(instructor.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmail = await _instructorRepository.GetByEmailAsync(dto.Email);
                if (existingEmail != null)
                    throw new DuplicateEmailException(dto.Email);
            }

            if (dto.ManagerId.HasValue)
            {
                var manager = await _instructorRepository.GetByInstructorIdAsync(dto.ManagerId.Value);
                if (manager == null)
                    throw new InvalidReferenceException("Manager (Instructor)", dto.ManagerId.Value);
            }

            if (dto.FirstName != null) instructor.FirstName = dto.FirstName;
            if (dto.LastName != null) instructor.LastName = dto.LastName;
            if (dto.Email != null) instructor.Email = dto.Email;
            if (dto.Salary.HasValue) instructor.Salary = dto.Salary.Value;
            if (dto.IsActive.HasValue) instructor.IsActive = dto.IsActive.Value;
            if (dto.ManagerId.HasValue) instructor.ManagerId = dto.ManagerId.Value;

            await _instructorRepository.UpdateInstructorAsync(instructor);

            return true;
        }

        public async Task<bool> DeleteInstructorAsync(int id)
        {
            var instructor = await _instructorRepository.GetByInstructorIdAsync(id);

            if (instructor == null)
                return false;

            await _instructorRepository.DeleteInstructorAsync(instructor);

            return true;
        }
    }
}
