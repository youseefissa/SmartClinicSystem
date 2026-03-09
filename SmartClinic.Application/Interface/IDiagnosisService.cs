using SmartClinic.Application.DTOs.Diagnosis;

namespace SmartClinic.Application.Interfaces
{
    public interface IDiagnosisService
    {
        Task<IEnumerable<DiagnosisDto>> GetAllDiagnosesAsync();
        Task<DiagnosisDto> GetDiagnosisByIdAsync(int id);
        Task<DiagnosisDto> CreateDiagnosisAsync(CreateDiagnosisDto dto);
        Task UpdateDiagnosisAsync(int id, UpdateDiagnosisDto dto);
        Task DeleteDiagnosisAsync(int id);
    }
}