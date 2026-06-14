namespace College_App.Data
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set;}
        public virtual ICollection<Result> Results { get; set;}
        public virtual ICollection<Schedule> Schedules { get; set;}

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
