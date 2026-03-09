using AutoMapper;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}