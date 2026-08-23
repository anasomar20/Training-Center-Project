namespace TrainingCenterBusinessLayer.DTOs.Students
{
    public class StudentDTO
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Status { get; set; }
        public DateTime RegisteredAt { get; set; }
    }
}