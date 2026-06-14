namespace College_App.Data.DTO_s
{
    public class PaymentReadDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public string Status    { get; set; }
        public string Reference     { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
