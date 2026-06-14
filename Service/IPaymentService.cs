using College_App.Data.DTO_s;

namespace College_App.Service
{
    public interface IPaymentService
    {
        Task<PaymentReadDto> CreateAsync(PaymentDto dto);
        Task<bool> MarkAsPaid(string reference);
        Task<List<PaymentReadDto>> GetAllAsync();
    }
}
