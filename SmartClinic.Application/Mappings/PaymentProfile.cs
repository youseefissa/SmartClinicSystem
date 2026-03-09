using AutoMapper;
using SmartClinic.Application.DTOs.Payment;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class PaymentProfile : Profile
    {
        public PaymentProfile()
        {
            CreateMap<Payment, PaymentDto>();
            CreateMap<CreatePaymentDto, Payment>();
            CreateMap<UpdatePaymentDto, Payment>();
        }
    }
}