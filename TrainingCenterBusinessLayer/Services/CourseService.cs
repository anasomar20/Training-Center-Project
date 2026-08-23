using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.Courses;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;
using TrainingCenterDataAccess.Repositories;
using TrainingCenterDataAccess.Repositories.Interfaces;
using TrainingCenterBusinessLayer.Exceptions;

namespace TrainingCenterBusinessLayer.Services
{
    public class CourseService:ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository CourseRepository, IInstructorRepository instructorRepository, IMapper mapper)
        {
            _courseRepository = CourseRepository;
            _instructorRepository = instructorRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<CourseDTO>> GetAllCoursesAsync(PaginationParams pagination)
        {
            var courses = await _courseRepository.GetAllCoursesAsync(pagination);
            var mappedItems = _mapper.Map<List<CourseDTO>>(courses.Items);
            return courses.WithItems(mappedItems);
        }
        public async Task<CourseDTO?> GetCourseByIdAsync(int id)
        {
            var course = await _courseRepository.GetByCourseIdAsync(id);
            return course == null ? null : _mapper.Map<CourseDTO>(course);
        }
        public async Task AddCourseAsync(CreateCourseDTO dto)
        {
            var existingCode = await _courseRepository.GetByCodeAsync(dto.Code);
            if (existingCode != null)
                throw new DuplicateCourseCodeException(dto.Code);

            var instructor = await _instructorRepository.GetByInstructorIdAsync(dto.InstructorId);
            if (instructor == null)
                throw new InvalidReferenceException("Instructor", dto.InstructorId);

            Course Course = new Course
            {
                Title = dto.Title,
                Code = dto.Code,
                Description = dto.Description,
                DurationHours = dto.DurationHours,
                Level = dto.Level,
                Status = dto.Status,
                Price = dto.Price,
                PublishedAt = dto.PublishedAt,
                InstructorId = dto.InstructorId
            };

            await _courseRepository.AddCourseAsync(Course);
        }
        public async Task<bool> UpdateCourseAsync(int id, UpdateCourseDTO dto)
        {
            var Course = await _courseRepository.GetByCourseIdAsync(id);

            if (Course == null)
                return false;

            if (!string.Equals(Course.Code, dto.Code, StringComparison.OrdinalIgnoreCase))
            {
                var existingCode = await _courseRepository.GetByCodeAsync(dto.Code);
                if (existingCode != null)
                    throw new DuplicateCourseCodeException(dto.Code);
            }

            if (dto.InstructorId != Course.InstructorId)
            {
                var instructor = await _instructorRepository.GetByInstructorIdAsync(dto.InstructorId);
                if (instructor == null)
                    throw new InvalidReferenceException("Instructor", dto.InstructorId);
            }

            Course.Title = dto.Title;
            Course.Code = dto.Code;
            Course.Description = dto.Description;
            Course.DurationHours = dto.DurationHours;
            Course.Level = dto.Level;
            Course.Status = dto.Status;
            Course.Price = dto.Price;
            Course.PublishedAt = dto.PublishedAt;
            Course.InstructorId = dto.InstructorId;

            await _courseRepository.UpdateCourseAsync(Course);

            return true;
        }

        public async Task<bool> PatchCourseAsync(int id, PatchCourseDTO dto)
        {
            var course = await _courseRepository.GetByCourseIdAsync(id);

            if (course == null)
                return false;

            if (dto.Code != null && !string.Equals(course.Code, dto.Code, StringComparison.OrdinalIgnoreCase))
            {
                var existingCode = await _courseRepository.GetByCodeAsync(dto.Code);
                if (existingCode != null)
                    throw new DuplicateCourseCodeException(dto.Code);
            }

            if (dto.InstructorId.HasValue && dto.InstructorId.Value != course.InstructorId)
            {
                var instructor = await _instructorRepository.GetByInstructorIdAsync(dto.InstructorId.Value);
                if (instructor == null)
                    throw new InvalidReferenceException("Instructor", dto.InstructorId.Value);
            }

            if (dto.Title != null) course.Title = dto.Title;
            if (dto.Code != null) course.Code = dto.Code;
            if (dto.Description != null) course.Description = dto.Description;
            if (dto.Price.HasValue) course.Price = dto.Price.Value;
            if (dto.Level != null) course.Level = dto.Level;
            if (dto.DurationHours.HasValue) course.DurationHours = dto.DurationHours.Value;
            if (dto.PublishedAt.HasValue) course.PublishedAt = dto.PublishedAt.Value;
            if (dto.Status != null) course.Status = dto.Status;
            if (dto.InstructorId.HasValue) course.InstructorId = dto.InstructorId.Value;

            await _courseRepository.UpdateCourseAsync(course);

            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var Course = await _courseRepository.GetByCourseIdAsync(id);

            if (Course == null)
                return false;

            await _courseRepository.DeleteCourseAsync(Course);

            return true;
        }
    }
}
