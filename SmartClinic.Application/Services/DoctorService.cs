using AutoMapper;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Application.Interfaces;
using SmartClinic.Application.Services;
using SmartClinic.Domain.Entities;

namespace SmartClinic.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repository;
        private readonly ISpecialtyRepository _specialtyRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository repository, ISpecialtyRepository specialtyRepository, IMapper mapper)
        {
            _repository = repository;
            _specialtyRepository = specialtyRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            var doctors = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto> GetDoctorByIdAsync(int id)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null)
                throw new SmartClinic.Application.Exceptions.NotFoundException("Doctor not found");
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            // validate specialty exists if provided
            if (dto.SpecialtyId.HasValue)
            {
                var spec = await _specialtyRepository.GetByIdAsync(dto.SpecialtyId.Value);
                if (spec == null)
                    throw new SmartClinic.Application.Exceptions.NotFoundException($"Specialty with id {dto.SpecialtyId.Value} not found");
            }

            await _repository.AddAsync(doctor);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task UpdateDoctorAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null)
                throw new SmartClinic.Application.Exceptions.NotFoundException("Doctor not found");
            // validate specialty exists if provided
            if (dto.SpecialtyId.HasValue)
            {
                var spec = await _specialtyRepository.GetByIdAsync(dto.SpecialtyId.Value);
                if (spec == null)
                    throw new SmartClinic.Application.Exceptions.NotFoundException($"Specialty with id {dto.SpecialtyId.Value} not found");
            }

            _mapper.Map(dto, doctor);
            await _repository.UpdateAsync(doctor);
        }

        public async Task DeleteDoctorAsync(int id)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null)
                throw new SmartClinic.Application.Exceptions.NotFoundException("Doctor not found");
            await _repository.DeleteAsync(doctor);
        }
    }
}