namespace College_App.Data.DTO_s
{
    public class ScheduleReadDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int LecturerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
