using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingCenterDataAccess.Entities
{
    public partial class Instructor
    {
        public int InstructorId { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public DateOnly HireDate { get; set; }

        public decimal Salary { get; set; }

        public int? ManagerId { get; set; }

        public bool IsActive { get; set; }

        public string PasswordHash { get; set; } = null!;

        public string Role { get; set; } = "Instructor";

        public string? RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenRevokedAt { get; set; }

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

        public virtual ICollection<Instructor> InverseManager { get; set; } = new List<Instructor>();

        public virtual Instructor? Manager { get; set; }

    }
}
