namespace TrainingCenterBusinessLayer.Exceptions
{
    public abstract class BusinessValidationException : Exception
    {
        protected BusinessValidationException(string message) : base(message) { }
    }

    public class DuplicateEnrollmentException : BusinessValidationException
    {
        public DuplicateEnrollmentException(int studentId, int courseId)
            : base($"Student {studentId} is already enrolled in course {courseId}.") { }
    }

    public class DuplicateStudentProfileException : BusinessValidationException
    {
        public DuplicateStudentProfileException(int studentId)
            : base($"Student {studentId} already has a profile. Use PATCH or PUT to update it instead.") { }
    }

    public class DuplicateEmailException : BusinessValidationException
    {
        public DuplicateEmailException(string email)
            : base($"An account with the email '{email}' already exists.") { }
    }

    public class DuplicateCourseCodeException : BusinessValidationException
    {
        public DuplicateCourseCodeException(string code)
            : base($"A course with the code '{code}' already exists.") { }
    }

    public class InvalidReferenceException : BusinessValidationException
    {
        public InvalidReferenceException(string entityName, int id)
            : base($"{entityName} with id {id} does not exist.") { }
    }

    public class InvalidDateException : BusinessValidationException
    {
        public InvalidDateException(string message) : base(message) { }
    }
}