using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartClinic.Application.Mappings
{
    public class PatientProfile:Profile
    {
        public PatientProfile()
        {
            CreateMap<Domain.Entities.Patient, DTOs.Patient.PatientDto>().ReverseMap();
            CreateMap<Domain.Entities.Patient, DTOs.Patient.CreatePatientDto>().ReverseMap();
            CreateMap<Domain.Entities.Patient, DTOs.Patient.UpdatePatientDto>().ReverseMap();
        }
    }
}
