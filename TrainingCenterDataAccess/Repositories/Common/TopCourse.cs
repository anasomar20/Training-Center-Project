namespace TrainingCenterDataAccess.Common
{
    public class TopCourse
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public int EnrollmentCount { get; set; }
    }
}