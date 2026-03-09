using AutoMapper;
using SmartClinic.Application.DTOs.Specialty;
using SmartClinic.Application.Interfaces;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Services
{
    public class SpecialtyService : ISpecialtyService
    {
        private readonly ISpecialtyRepository _repository;
        private readonly IMapper _mapper;

        public SpecialtyService(ISpecialtyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SpecialtyDto>> GetAllSpecialtiesAsync()
        {
            var specialties = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SpecialtyDto>>(specialties);
        }

        public async Task<SpecialtyDto> GetSpecialtyAsync(int id)
        {
            var specialty = await _repository.GetByIdAsync(id);
            if (specialty == null)
                throw new SmartClinic.Application.Exceptions.NotFoundException("Specialty not found");
            return _mapper.Map<SpecialtyDto>(specialty);
        }

        public async Task<SpecialtyDto> CreateSpecialtyAsync(CreateSpecialtyDto dto)
        {
            var specialty = _mapper.Map<Specialty>(dto);
            await _repository.AddAsync(specialty);
            return _mapper.Map<SpecialtyDto>(specialty);
        }
    }
}