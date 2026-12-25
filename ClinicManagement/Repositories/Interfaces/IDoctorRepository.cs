using ClinicManagement.Contexts;
using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor, int>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
        Task<bool> HasAppointmentAsync(int id, CancellationToken ct = default);
    }
}
