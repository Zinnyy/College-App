using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Data.Repository;

namespace College_App.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly ICollegeRepository<Payment> _paymentRepo;
        private readonly ICollegeRepository<Students> _studentRepo;
        private readonly IMapper _mapper;
        public PaymentService(ICollegeRepository<Payment> paymentRepo, ICollegeRepository<Students> studentRepo, IMapper mapper)
        {
            _paymentRepo = paymentRepo;
            _studentRepo = studentRepo;
            _mapper = mapper;
        }

        public async Task<PaymentReadDto> CreateAsync(PaymentDto dto)
        {
            var student = await _studentRepo.GetAsync(s => s.Id == dto.StudentId);
            if(student == null)
                throw new Exception("Student not found");

            //generate unique reference for the payment
            var reference = Guid.NewGuid().ToString();

            var payment = new Payment
            {
                StudentId = dto.StudentId,
                Amount = dto.Amount,
                Status = "Pending",
                Reference = reference,
                CreatedDate = DateTime.Now
            };

            var createdPayment = await _paymentRepo.CreateAsync(payment);
            return _mapper.Map<PaymentReadDto>(createdPayment);
        }

        public async Task<List<PaymentReadDto>> GetAllAsync()
        {
           var payments = await  _paymentRepo.GetAllAsync();
            return _mapper.Map<List<PaymentReadDto>>(payments);
        }

        public async Task<bool> MarkAsPaid(string reference)
        {
            var payment = await _paymentRepo.GetAsync(p => p.Reference == reference, true);
            if(payment == null)
                throw new Exception("Payment not found");

            payment.Status = "Paid";
            await _paymentRepo.UpdateAsync(payment);
            return true;
        }
    }
}
