namespace College_App.Data
{
    public class ScheduleDto
    {
        public int CourseId { get; set; }
        public int LecturerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
