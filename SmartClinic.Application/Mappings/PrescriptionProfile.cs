using AutoMapper;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class PrescriptionProfile : Profile
    {
        public PrescriptionProfile()
        {
            CreateMap<Prescription, PrescriptionDto>();
            CreateMap<CreatePrescriptionDto, Prescription>();
            CreateMap<UpdatePrescriptionDto, Prescription>();
        }
    }
}