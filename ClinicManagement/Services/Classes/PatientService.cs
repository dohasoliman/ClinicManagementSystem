using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class PatientService(IPatientRepository patientRepository, IMapper mapper) : IPatientService
    {
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await patientRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetById(id, ct);
            return mapper.Map<PatientDto>(patient);
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if(await patientRepository.AnyAsync(P => P.Phone == dto.Phone))
                throw new ConflictException($"This phone {dto.Phone} is already used");

            var patient = mapper.Map<Patient>(dto);
            await patientRepository.AddAsync(patient, ct);
            return mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetById(id,ct);
            if(patient is null) return false;

            if (await patientRepository.AnyAsync(P => P.Phone == dto.Phone && P.Id != id))
                throw new ConflictException($"This phone {dto.Phone} is already used");

            mapper.Map(dto, patient);
            return await patientRepository.UpdateAsync(patient, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetById(id, ct);
            if (patient is null) return false;

            var appointments = await patientRepository.HasAppointmentAsync(patient.Id, ct);
            if (appointments)
                throw new ConflictException($"cant delete a patient with upcoming appointments");

            return await patientRepository.DeleteAsync(patient, ct) > 0;
        }

        public async Task<IEnumerable<AppointmentDto?>> GetByIdWithAppointmentAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdWithAppointmenAsync(id, ct);
            if (patient is null)
                throw new NotFoundException("Patient not Found");
            return mapper.Map<IEnumerable<AppointmentDto>>(patient.Appointments);
        }
    }
}
