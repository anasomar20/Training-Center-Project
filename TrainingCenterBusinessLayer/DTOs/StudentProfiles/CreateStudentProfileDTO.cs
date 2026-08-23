using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.StudentProfiles
{
    public class CreateStudentProfileDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a valid id.")]
        public int StudentId { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        [StringLength(500)]
        public string Bio { get; set; }

        [Url]
        [StringLength(200)]
        public string LinkedInUrl { get; set; }
    }
}
