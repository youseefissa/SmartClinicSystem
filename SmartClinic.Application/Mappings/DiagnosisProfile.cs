using AutoMapper;
using SmartClinic.Application.DTOs.Diagnosis;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class DiagnosisProfile : Profile
    {
        public DiagnosisProfile()
        {
            CreateMap<Diagnosis, DiagnosisDto>();
            CreateMap<CreateDiagnosisDto, Diagnosis>();
            CreateMap<UpdateDiagnosisDto, Diagnosis>();
        }
    }
}