using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService(IDoctorRepository doctorRepository, IMapper mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors =  await doctorRepository.GetAllWithClinicAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await doctorRepository.AnyAsync(D => D.Email == dto.Email))
                throw new ConflictException($"Email {dto.Email} is already used");

            if (await doctorRepository.AnyAsync(D => D.Phone == dto.Phone))
                throw new ConflictException($"{dto.Phone} is already used");

            var doctor = mapper.Map<Doctor>(dto);
            await doctorRepository.AddAsync(doctor, ct);
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetById(id, ct);
            if (doctor is null) return false;

            if (await doctorRepository.AnyAsync(D => D.Email == dto.Email && D.Id != id))
                throw new ConflictException($"Email {dto.Email} is already used");
            //wla a3mlhom el etnen fe wahda w khalas?
            if (await doctorRepository.AnyAsync(D => D.Phone == dto.Phone && D.Id != id))
                throw new ConflictException($"{dto.Phone} is already used");

            mapper.Map(doctor, dto);
            return await doctorRepository.UpdateAsync(doctor) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetById(id, ct);
            if (doctor is null) return false;

            var appointments = await doctorRepository.HasAppointmentAsync(doctor.Id,ct);
            if (appointments)
                throw new ConflictException($"cant delete a doctor with upcoming appointments");

            return await doctorRepository.DeleteAsync(doctor) > 0;
        }
    }
}
