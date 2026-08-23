using AutoMapper;
using TrainingCenterBusinessLayer.DTOs.Courses;
using TrainingCenterBusinessLayer.DTOs.Enrollments;
using TrainingCenterBusinessLayer.DTOs.Instructors;
using TrainingCenterBusinessLayer.DTOs.StudentProfiles;
using TrainingCenterBusinessLayer.DTOs.Students;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterBusinessLayer.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
        
            CreateMap<Student, StudentDTO>()
                .ForMember(d => d.FullName,
                    opt => opt.MapFrom(s => $"{s.FirstName} {s.LastName}"))
                .ForMember(d => d.Phone,
                    opt => opt.MapFrom(s => s.PhoneNumber));

            CreateMap<Instructor, InstructorDTO>();

            CreateMap<Course, CourseDTO>();

            CreateMap<Enrollment, EnrollmentsDTO>();

            CreateMap<StudentProfile, StudentProfileDTO>();
        }
    }
}
