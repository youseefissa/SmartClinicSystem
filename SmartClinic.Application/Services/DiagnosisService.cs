using AutoMapper;
using SmartClinic.Application.DTOs.Diagnosis;
using SmartClinic.Application.Interfaces;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Services
{
    public class DiagnosisService : IDiagnosisService
    {
        private readonly IDiagnosisRepository _repository;
        private readonly IMapper _mapper;

        public DiagnosisService(IDiagnosisRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DiagnosisDto>> GetAllDiagnosesAsync()
        {
            var diagnoses = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<DiagnosisDto>>(diagnoses);
        }

        public async Task<DiagnosisDto> GetDiagnosisByIdAsync(int id)
        {
            var diagnosis = await _repository.GetByIdAsync(id);
            if (diagnosis == null)
                throw new Exception("Diagnosis not found");
            return _mapper.Map<DiagnosisDto>(diagnosis);
        }

        public async Task<DiagnosisDto> CreateDiagnosisAsync(CreateDiagnosisDto dto)
        {
            var diagnosis = _mapper.Map<Diagnosis>(dto);
            await _repository.AddAsync(diagnosis);
            return _mapper.Map<DiagnosisDto>(diagnosis);
        }

        public async Task UpdateDiagnosisAsync(int id, UpdateDiagnosisDto dto)
        {
            var diagnosis = await _repository.GetByIdAsync(id);
            if (diagnosis == null)
                throw new Exception("Diagnosis not found");
            _mapper.Map(dto, diagnosis);
            await _repository.UpdateAsync(diagnosis);
        }

        public async Task DeleteDiagnosisAsync(int id)
        {
            var diagnosis = await _repository.GetByIdAsync(id);
            if (diagnosis == null)
                throw new Exception("Diagnosis not found");
            await _repository.DeleteAsync(diagnosis);
        }
    }
}