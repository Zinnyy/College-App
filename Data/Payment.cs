namespace College_App.Data
{
    public class Payment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students Students { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } // Pending, Success, Failed

        public string Reference { get; set; } // Unique payment reference

        public string TransactionId { get; set; } // From payment gateway

        public string PaymentGateway { get; set; } // Paystack, Flutterwave

        public DateTime PaymentDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
