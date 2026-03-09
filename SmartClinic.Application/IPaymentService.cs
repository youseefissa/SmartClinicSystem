using SmartClinic.Application.DTOs.Payment;

namespace SmartClinic.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<PaymentDto> GetPaymentByIdAsync(int id);
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto);
        Task UpdatePaymentAsync(int id, UpdatePaymentDto dto);
        Task DeletePaymentAsync(int id);
    }
}