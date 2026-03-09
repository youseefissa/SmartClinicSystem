using SmartClinic.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartClinic.Application.Interfaces
{
    public interface ISpecialtyRepository 
    {
        Task<IEnumerable<Specialty>> GetAllAsync();
        Task<Specialty?> GetByIdAsync(int id);
        Task AddAsync(Specialty specialty);

    }
}
