using SmartClinic.Application.DTOs;
using SmartClinic.Application.DTOs.Appointment;

namespace SmartClinic.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto> GetAppointmentByIdAsync(int id);
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task UpdateAppointmentAsync(int id, UpdateAppointmentDto dto);
        Task DeleteAppointmentAsync(int id);
    }
}