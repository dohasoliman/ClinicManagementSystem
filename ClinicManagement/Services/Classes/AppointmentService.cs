using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class AppointmentService(
        IAppointmentRepository appointmentRepository,
        IMapper mapper,
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository) : IAppointmentService
    {
        public async Task<IEnumerable<AppointmentDto>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var appointments = await appointmentRepository.SerachAsync(doctorId, date, ct);
            return mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentRepository.GetById(id, ct);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id: {id} is not found");

            return mapper.Map<AppointmentDto>(appointment);
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, ct);
            if (doctor is null) throw new BadRequestException($"Doctor with id: {dto.DoctorId} doesnt exist");

            if(!doctor.Clinic.IsActive) 
                throw new BadRequestException($"Clinic with name: {doctor.Clinic.Name} is not active");

            if(! await patientRepository.AnyAsync(P => P.Id == dto.PatientId, ct)) 
                throw new BadRequestException($"Patient with id: {dto.PatientId} doesnt exist");

            var end = dto.StartDate.AddMinutes(dto.DurationMinutes);
            if (await appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartDate, end, ct))
                throw new ConflictException($"the doctor already has an appointment at that time");

            if(await appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartDate, end, ct))
                throw new ConflictException($"the patient already has an appointment at that time");

            var appointment = mapper.Map<Appointment>(dto);
            await appointmentRepository.AddAsync(appointment, ct);
            return mapper.Map<AppointmentDto>(appointment);
        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentRepository.GetById(id, ct);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id: {id} is not found");

            if(appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"this appointment cant be cancelled");

            if(appointment.StartTime <= DateTime.Now)
                throw new ConflictException($"this appointment cant be cancelled");

            appointment.Status = AppointmentStatus.Cancelled;
            await appointmentRepository.UpdateAsync(appointment, ct);
            return true;

        }

    }
}
