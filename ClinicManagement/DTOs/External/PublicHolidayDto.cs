namespace ClinicManagement.DTOs.External
{
    public record PublicHolidayDto(DateOnly Date, string Name, string[]? HolidayTypes);
}
