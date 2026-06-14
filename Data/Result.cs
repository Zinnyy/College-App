namespace College_App.Data
{
    public class Result
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students Students { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public decimal Score { get; set; }
        public string Grade { get; set; }
    }
}
