using AutoMapper;
using SmartClinic.Application.DTOs;
using SmartClinic.Application.DTOs.Appointment;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Mappings
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentDto>();
            CreateMap<CreateAppointmentDto, Appointment>();
            CreateMap<UpdateAppointmentDto, Appointment>();
        }
    }
}