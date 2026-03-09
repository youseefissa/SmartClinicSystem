using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Interfaces
{
    public interface IDiagnosisRepository
    {
        Task<IEnumerable<Diagnosis>> GetAllAsync();
        Task<Diagnosis?> GetByIdAsync(int id);
        Task AddAsync(Diagnosis diagnosis);
        Task UpdateAsync(Diagnosis diagnosis);
        Task DeleteAsync(Diagnosis diagnosis);
    }
}