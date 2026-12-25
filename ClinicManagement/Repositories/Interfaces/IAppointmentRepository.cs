using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment,int>
    {
        Task<IEnumerable<Appointment>> SerachAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default);


    }
}
