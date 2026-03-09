using AutoMapper;
using SmartClinic.Application.DTOs.Specialty;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class SpecialtyProfile : Profile
    {
        public SpecialtyProfile()
        {
            CreateMap<Specialty, SpecialtyDto>();
            CreateMap<CreateSpecialtyDto, Specialty>();
        }
    }
}
