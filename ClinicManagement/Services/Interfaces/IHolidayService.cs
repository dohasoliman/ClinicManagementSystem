namespace ClinicManagement.Services.Interfaces
{
    public interface IHolidayService
    {
        Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default);
    }
}
