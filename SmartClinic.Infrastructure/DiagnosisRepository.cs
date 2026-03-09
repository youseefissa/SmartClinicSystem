using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Interfaces;
using SmartClinic.Domain.Entities;
using SmartClinic.Infrastructure.Persistence;

namespace SmartClinic.Infrastructure.Repositories
{
    public class DiagnosisRepository : IDiagnosisRepository
    {
        private readonly ApplicationDbContext _context;

        public DiagnosisRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Diagnosis>> GetAllAsync()
        {
            return await _context.Diagnoses.ToListAsync();
        }

        public async Task<Diagnosis?> GetByIdAsync(int id)
        {
            return await _context.Diagnoses.FindAsync(id);
        }

        public async Task AddAsync(Diagnosis diagnosis)
        {
            await _context.Diagnoses.AddAsync(diagnosis);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Diagnosis diagnosis)
        {
            _context.Diagnoses.Update(diagnosis);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Diagnosis diagnosis)
        {
            _context.Diagnoses.Remove(diagnosis);
            await _context.SaveChangesAsync();
        }
    }
}