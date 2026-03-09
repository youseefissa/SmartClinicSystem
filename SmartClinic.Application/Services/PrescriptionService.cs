using AutoMapper;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Application.Interfaces;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IPrescriptionRepository _repository;
        private readonly IMapper _mapper;

        public PrescriptionService(IPrescriptionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync()
        {
            var prescriptions = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PrescriptionDto>>(prescriptions);
        }

        public async Task<PrescriptionDto> GetPrescriptionByIdAsync(int id)
        {
            var prescription = await _repository.GetByIdAsync(id);
            if (prescription == null)
                throw new Exception("Prescription not found");
            return _mapper.Map<PrescriptionDto>(prescription);
        }

        public async Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto)
        {
            var prescription = _mapper.Map<Prescription>(dto);
            await _repository.AddAsync(prescription);
            return _mapper.Map<PrescriptionDto>(prescription);
        }

        public async Task UpdatePrescriptionAsync(int id, UpdatePrescriptionDto dto)
        {
            var prescription = await _repository.GetByIdAsync(id);
            if (prescription == null)
                throw new Exception("Prescription not found");
            _mapper.Map(dto, prescription);
            await _repository.UpdateAsync(prescription);
        }

        public async Task DeletePrescriptionAsync(int id)
        {
            var prescription = await _repository.GetByIdAsync(id);
            if (prescription == null)
                throw new Exception("Prescription not found");
            await _repository.DeleteAsync(prescription);
        }
    }
}