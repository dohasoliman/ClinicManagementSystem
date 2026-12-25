using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class PatientRepository(ClinicDbContext dbContext) : GenericRepository<Patient, int>(dbContext), IPatientRepository
    {
        public async Task<Patient?> GetByIdWithAppointmenAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Patients.Include(P => P.Appointments).ThenInclude(A => A.Doctor).ThenInclude(D => D.Clinic).FirstOrDefaultAsync(P => P.Id == id, ct);
        }

        public async Task<bool> HasAppointmentAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Appointments.AnyAsync(A => A.PatientId == id && A.Status == AppointmentStatus.Scheduled,ct);
        }
    }
}
