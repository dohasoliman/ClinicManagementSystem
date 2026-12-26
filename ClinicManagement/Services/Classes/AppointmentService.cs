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
        IPatientRepository patientRepository,
        ILogger<AppointmentService> logger,
        IHolidayService holidayService) : IAppointmentService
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
                Reject($"Clinic with name: {doctor.Clinic.Name} is not active",dto);

            if(! await patientRepository.AnyAsync(P => P.Id == dto.PatientId, ct)) 
                throw new BadRequestException($"Patient with id: {dto.PatientId} doesnt exist");

            //public holidays
            if (await holidayService.IsPublicHolidayAsync(DateOnly.FromDateTime(dto.StartDate), ct))
                Reject("the clinic is closed on public holidays", dto);

            var end = dto.StartDate.AddMinutes(dto.DurationMinutes);
            if (await appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartDate, end, ct))
                Reject($"the doctor already has an appointment at that time",dto);

            if(await appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartDate, end, ct))
                Reject($"the patient already has an appointment at that time",dto);

            var appointment = mapper.Map<Appointment>(dto);
            await appointmentRepository.AddAsync(appointment, ct);

            logger.LogInformation("Appointment {AppointmentId} booked for patient {PatientId} with doctor {DoctorId} at {StartDate}",
                appointment.Id, appointment.PatientId, appointment.DoctorId, appointment.StartTime);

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
            logger.LogInformation("Appointment {AppointmentId} cancelled successfully", id);
            return true;
            
        }

        public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentRepository.GetById(id, ct);
            if (appointment is null)
            {
                logger.LogWarning("Appointment with id {Id} not found",id);
                throw new NotFoundException($"appointment with id {id} is not found ");
            }

            if(appointment.Status != AppointmentStatus.Scheduled)
            {
                logger.LogWarning("only scheduled appointments can be comleted: status {Status}", appointment.Status);
                throw new ConflictException($"this appointment cant be completed");
            }

            if (appointment.StartTime <= DateTime.Now)
            {
                logger.LogWarning("appointments can be comleted only after the started: startDate {StartDate}", appointment.StartTime);
                throw new ConflictException($"this appointment cant be completed");
            }

            appointment.Status = AppointmentStatus.Completed;
            await appointmentRepository.UpdateAsync(appointment, ct);
            logger.LogInformation("Appointment {AppointmentId} completed successfully", id);
            return true;
        }

        private void Reject(string reason,CreateAppointmentDto dto)
        {
            logger.LogWarning("Booking for patient {PatientId} with doctor {DoctorId} at {StartTime} : {Reason}", dto.PatientId, dto.DoctorId, dto.StartDate, reason);
            throw new ConflictException(reason);
        }

    }
}
