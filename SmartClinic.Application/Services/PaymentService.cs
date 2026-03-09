using AutoMapper;
using SmartClinic.Application.DTOs.Payment;
using SmartClinic.Application.Interfaces;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IMapper _mapper;

        public PaymentService(IPaymentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto> GetPaymentByIdAsync(int id)
        {
            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                throw new Exception("Payment not found");
            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto)
        {
            var payment = _mapper.Map<Payment>(dto);
            await _repository.AddAsync(payment);
            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task UpdatePaymentAsync(int id, UpdatePaymentDto dto)
        {
            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                throw new Exception("Payment not found");
            _mapper.Map(dto, payment);
            await _repository.UpdateAsync(payment);
        }

        public async Task DeletePaymentAsync(int id)
        {
            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                throw new Exception("Payment not found");
            await _repository.DeleteAsync(payment);
        }
    }
}