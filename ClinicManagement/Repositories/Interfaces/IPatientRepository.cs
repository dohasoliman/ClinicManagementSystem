using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient,int>
    {
        Task<bool> HasAppointmentAsync(int id, CancellationToken ct = default);
        Task<Patient?> GetByIdWithAppointmenAsync(int id , CancellationToken ct = default);
    }
}
