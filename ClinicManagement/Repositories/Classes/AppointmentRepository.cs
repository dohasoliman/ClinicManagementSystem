using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class AppointmentRepository(ClinicDbContext dbContext) : GenericRepository<Appointment, int>(dbContext), IAppointmentRepository
    {
        public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Appointments.Include(A => A.Patient).Include(A => A.Doctor).ThenInclude(D => D.Clinic).FirstOrDefaultAsync(A => A.Id == id, ct);
        }

        public async Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await dbContext.Appointments.AnyAsync(A => A.DoctorId == doctorId
                                         && A.Status == AppointmentStatus.Scheduled
                                         && A.StartTime < end && start < A.EndTime,ct);
        }

        public async Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await dbContext.Appointments.AnyAsync(A => A.PatientId == patientId
                                        && A.Status == AppointmentStatus.Scheduled
                                        && A.StartTime < end && start < A.EndTime, ct);
        }
       

        public async Task<IEnumerable<Appointment>> SerachAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = dbContext.Appointments.Include(A => A.Patient).Include(A => A.Doctor).ThenInclude(D => D.Clinic).AsNoTracking();
            if (doctorId is not null)
                query = query.Where(A => A.DoctorId == doctorId);

            if (date is not null)
                query = query.Where(A => A.StartTime >= date.Value.ToDateTime(TimeOnly.MinValue) && A.StartTime < date.Value.ToDateTime(TimeOnly.MinValue).AddDays(1));

            return await query.ToListAsync();
        }
    }
}
