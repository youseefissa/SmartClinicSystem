using SmartClinic.Application.DTOs.Prescription;

namespace SmartClinic.Application.Interfaces
{
    public interface IPrescriptionService
    {
        Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync();
        Task<PrescriptionDto> GetPrescriptionByIdAsync(int id);
        Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto);
        Task UpdatePrescriptionAsync(int id, UpdatePrescriptionDto dto);
        Task DeletePrescriptionAsync(int id);
    }
}