using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.Enrollments;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;
using TrainingCenterDataAccess.Repositories.Interfaces;
using TrainingCenterBusinessLayer.Exceptions;

namespace TrainingCenterBusinessLayer.Services
{
    public class EnrollmentService:IEnrollmentService
    {
        private readonly IEnrollmentRepository _EnrollmentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public EnrollmentService(
            IEnrollmentRepository EnrollmentRepository,
            IStudentRepository studentRepository,
            ICourseRepository courseRepository,
            IMapper mapper)
        {
            _EnrollmentRepository = EnrollmentRepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<EnrollmentsDTO>> GetAllEnrollmentsAsync(PaginationParams pagination)
        {
            var enrollments = await _EnrollmentRepository.GetAllEnrollmentsAsync(pagination);
            var mappedItems = _mapper.Map<List<EnrollmentsDTO>>(enrollments.Items);
            return enrollments.WithItems(mappedItems);
        }
        public async Task<EnrollmentsDTO?> GetEnrollmentByIdAsync(int id)
        {
            var enrollment = await _EnrollmentRepository.GetByEnrollmentIdAsync(id);
            return enrollment == null ? null : _mapper.Map<EnrollmentsDTO>(enrollment);
        }
        public async Task AddEnrollmentAsync(CreateEnrollmentDTO dto, bool isCallerAdmin)
        {
            if (!isCallerAdmin)
            {
                if (dto.Status != "Active")
                    throw new UnauthorizedAccessException("A student can only self-enroll with Active status.");

                if (dto.ProgressPercent != 0 || dto.FinalGrade.HasValue || dto.CompletionDate.HasValue)
                    throw new UnauthorizedAccessException("A student cannot set progress, grade, or completion date at enrollment time.");
            }

            var student = await _studentRepository.GetByStudentIdAsync(dto.StudentId);
            if (student == null)
                throw new InvalidReferenceException("Student", dto.StudentId);

            var course = await _courseRepository.GetByCourseIdAsync(dto.CourseId);
            if (course == null)
                throw new InvalidReferenceException("Course", dto.CourseId);

            var existingEnrollments = await _EnrollmentRepository.GetByStudentIdAsync(dto.StudentId);
            if (existingEnrollments.Any(e => e.CourseId == dto.CourseId))
                throw new DuplicateEnrollmentException(dto.StudentId, dto.CourseId);

            if (dto.CompletionDate.HasValue && dto.CompletionDate.Value < dto.EnrollmentDate)
                throw new InvalidDateException("Completion date cannot be before the enrollment date.");

            Enrollment enrollment = new Enrollment
            {
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                Status = dto.Status,
                ProgressPercent = dto.ProgressPercent,
                EnrollmentDate = dto.EnrollmentDate,
                FinalGrade = dto.FinalGrade,
                CompletionDate = dto.CompletionDate
            };

            await _EnrollmentRepository.AddEnrollmentAsync(enrollment);
        }
        public async Task<bool> UpdateEnrollmentAsync(int id, UpdateEnrollmentDTO dto, bool isCallerAdmin)
        {
            var enrollment = await _EnrollmentRepository.GetByEnrollmentIdAsync(id);

            if (enrollment == null)
                return false;

            if (!isCallerAdmin)
            {
                bool progressChanged = dto.ProgressPercent != enrollment.ProgressPercent;
                bool gradeChanged = dto.FinalGrade != enrollment.FinalGrade;
                bool completionChanged = dto.CompletionDate != enrollment.CompletionDate;

                if (progressChanged || gradeChanged || completionChanged)
                    throw new UnauthorizedAccessException("Only an Admin can change progress, grade, or completion date.");

                if (dto.Status != enrollment.Status && dto.Status != "Dropped")
                    throw new UnauthorizedAccessException("A student can only withdraw (set Status to Dropped).");
            }

            if (dto.CompletionDate.HasValue && dto.CompletionDate.Value < dto.EnrollmentDate)
                throw new InvalidDateException("Completion date cannot be before the enrollment date.");

            enrollment.CourseId = dto.CourseId;
            enrollment.StudentId = dto.StudentId;
            enrollment.Status = dto.Status;
            enrollment.ProgressPercent = dto.ProgressPercent;
            enrollment.EnrollmentDate = dto.EnrollmentDate;
            enrollment.FinalGrade = dto.FinalGrade;
            enrollment.CompletionDate = dto.CompletionDate;

            await _EnrollmentRepository.UpdateEnrollmentAsync(enrollment);

            return true;
        }

        public async Task<bool> PatchEnrollmentAsync(int id, PatchEnrollmentDTO dto, bool isCallerAdmin)
        {
            var enrollment = await _EnrollmentRepository.GetByEnrollmentIdAsync(id);

            if (enrollment == null)
                return false;

            if (!isCallerAdmin)
            {
                if (dto.ProgressPercent.HasValue || dto.FinalGrade.HasValue || dto.CompletionDate.HasValue)
                    throw new UnauthorizedAccessException("Only an Admin can change progress, grade, or completion date.");

                if (dto.Status != null && dto.Status != "Dropped")
                    throw new UnauthorizedAccessException("A student can only withdraw (set Status to Dropped).");
            }

            var newCompletionDate = dto.CompletionDate ?? enrollment.CompletionDate;
            if (newCompletionDate.HasValue && newCompletionDate.Value < enrollment.EnrollmentDate)
                throw new InvalidDateException("Completion date cannot be before the enrollment date.");

            if (dto.CompletionDate.HasValue) enrollment.CompletionDate = dto.CompletionDate.Value;
            if (dto.ProgressPercent.HasValue) enrollment.ProgressPercent = dto.ProgressPercent.Value;
            if (dto.FinalGrade.HasValue) enrollment.FinalGrade = dto.FinalGrade.Value;
            if (dto.Status != null) enrollment.Status = dto.Status;

            await _EnrollmentRepository.UpdateEnrollmentAsync(enrollment);

            return true;
        }
        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _EnrollmentRepository.GetByEnrollmentIdAsync(id);

            if (enrollment == null)
                return false;

            await _EnrollmentRepository.DeleteEnrollmentAsync(enrollment);

            return true;
        }

        public async Task<List<EnrollmentsDTO>> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            var enrollments = await _EnrollmentRepository.GetByStudentIdAsync(studentId);
            return _mapper.Map<List<EnrollmentsDTO>>(enrollments);
        }
    }
}
