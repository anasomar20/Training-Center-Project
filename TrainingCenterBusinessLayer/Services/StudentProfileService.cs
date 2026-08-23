using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.StudentProfiles;
using TrainingCenterBusinessLayer.DTOs.Students;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;
using TrainingCenterDataAccess.Repositories;
using TrainingCenterDataAccess.Repositories.Interfaces;
using TrainingCenterBusinessLayer.Exceptions;

namespace TrainingCenterBusinessLayer.Services
{
    public class StudentProfileService:IStudentProfileService
    {
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly IMapper _mapper;

        public StudentProfileService(IStudentProfileRepository studentProfileRepository, IMapper mapper)
        {
            _studentProfileRepository = studentProfileRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<StudentProfileDTO>> GetAllStudentProfilesAsync(PaginationParams pagination)
        {
            var profiles = await _studentProfileRepository.GetAllStudentProfilesAsync(pagination);
            var mappedItems = _mapper.Map<List<StudentProfileDTO>>(profiles.Items);
            return profiles.WithItems(mappedItems);
        }
        public async Task<StudentProfileDTO?> GetStudentProfileByIdAsync(int id)
        {
            var profile = await _studentProfileRepository.GetStudentProfileByIdAsync(id);
            return profile == null ? null : _mapper.Map<StudentProfileDTO>(profile);
        }

        public async Task AddStudentProfileAsync(CreateStudentProfileDTO dto)
        {
            StudentProfile studentProfile = new StudentProfile
            {
                StudentId = dto.StudentId,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country,
                Bio = dto.Bio,
                LinkedInUrl = dto.LinkedInUrl
            };

            await _studentProfileRepository.AddStudentProfileAsync(studentProfile);

        }
        public async Task<bool> UpdateStudentProfileAsync(int id, UpdateStudentProfileDTO dto)
        {
            var studentProfile = await _studentProfileRepository.GetStudentProfileByIdAsync(id);

            if (studentProfile == null)
                return false;

            studentProfile.Address = dto.Address;
            studentProfile.City = dto.City;
            studentProfile.Country = dto.Country;
            studentProfile.Bio = dto.Bio;
            studentProfile.LinkedInUrl = dto.LinkedInUrl;

            await _studentProfileRepository.UpdateStudentProfileAsync(studentProfile);

            return true;
        }

        public async Task<bool> PatchStudentProfileAsync(int id, PatchStudentProfileDTO dto)
        {
            var profile = await _studentProfileRepository.GetStudentProfileByIdAsync(id);

            if (profile == null)
                return false;

            if (dto.Address != null) profile.Address = dto.Address;
            if (dto.City != null) profile.City = dto.City;
            if (dto.Country != null) profile.Country = dto.Country;
            if (dto.Bio != null) profile.Bio = dto.Bio;
            if (dto.LinkedInUrl != null) profile.LinkedInUrl = dto.LinkedInUrl;

            await _studentProfileRepository.UpdateStudentProfileAsync(profile);

            return true;
        }

        public async Task<bool> DeleteStudentProfileAsync(int id)
        {
            var student = await _studentProfileRepository.GetStudentProfileByIdAsync(id);

            if (student == null)
                return false;

            await _studentProfileRepository.DeleteStudentProfileAsync(student);

            return true;
        }
    }
}
