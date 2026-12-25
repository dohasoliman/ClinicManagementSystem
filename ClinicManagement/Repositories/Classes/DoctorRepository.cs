using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class DoctorRepository(ClinicDbContext dbContext) : GenericRepository<Doctor,int>(dbContext) ,IDoctorRepository
    {
        public async Task<bool> HasAppointmentAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Appointments.AnyAsync(A => A.DoctorId == id && A.Status == AppointmentStatus.Scheduled, ct);
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await dbContext.Doctors.Include(D => D.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Doctors.Include(D => D.Clinic).FirstOrDefaultAsync(D => D.Id == id,ct);
        }
    }
}
