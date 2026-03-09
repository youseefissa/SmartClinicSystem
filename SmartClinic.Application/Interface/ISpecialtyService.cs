using SmartClinic.Application.DTOs.Specialty;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartClinic.Application.Interfaces
{
    public interface ISpecialtyService
    {
        Task<IEnumerable<SpecialtyDto>> GetAllSpecialtiesAsync();
        Task<SpecialtyDto> GetSpecialtyAsync(int id);
        Task<SpecialtyDto> CreateSpecialtyAsync(CreateSpecialtyDto dto);
    }
}
