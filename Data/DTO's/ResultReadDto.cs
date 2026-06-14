namespace College_App.Data.DTO_s
{
    public class ResultReadDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public decimal Score { get; set; }
        public string? Grade { get; set; }
    }
}
