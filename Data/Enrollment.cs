namespace College_App.Data
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students Student { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public DateTime EnrolledDate { get; set; }
    }
}
