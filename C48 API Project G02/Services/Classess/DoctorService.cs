using AutoMapper;
using C48_API_Project_G02.DTOS.doctors;
using C48_API_Project_G02.Entities;
using C48_API_Project_G02.Repositories.Interfaces;
using C48_API_Project_G02.Services.Interfaces;

namespace C48_API_Project_G02.Services.Classess
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;
        public DoctorService(IGenericRepository<Doctor> doctorRepository, IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }
        private async Task<DoctorDto> ToDtoAsync(Doctor doctor, CancellationToken ct)
        {
            doctor.Clinic = (await _clinicRepository.GetByIdAsync(doctor.ClinicId, ct))!;
            return _mapper.Map<DoctorDto>(doctor);
        }
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            var result = new List<DoctorDto>();
            foreach (var doctor in doctors)
            {
                result.Add(await ToDtoAsync(doctor, ct));
            }
            return result;
        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return null;
            return await ToDtoAsync(doctor, ct);
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return await ToDtoAsync(doctor, ct);
        }
        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            _mapper.Map(dto, doctor);
            return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
        }
    }
}
