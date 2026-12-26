using ClinicManagement.DTOs.External;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Settings;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ClinicManagement.Services.Classes
{
    public class HolidayService(
        HttpClient httpClient,
        IOptions<HolidayApiSettings> options,
        ILogger<HolidayService> logger
        ) : IHolidayService
    {
        public async Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default)
        {
            try
            {
                //send request
                var response = await httpClient.GetAsync($"api/v4/Holidays/{options.Value.CountryCode}/{date.Year}",ct);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("Holidays Api return {StatusCode} - Booking allowed", (int)response.StatusCode);
                    return false;
                }
                response.EnsureSuccessStatusCode();

                var holidays = await response.Content.ReadFromJsonAsync<IEnumerable<PublicHolidayDto>>(ct) ?? [];
                return holidays.Any(H => H.Date == date && (H.HolidayTypes?.Contains("Public") ?? true));
            }
            catch(Exception ex) when(ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                logger.LogWarning(ex, "Holiday Api is unavailable - Booking allowed");
                return false;
            }
        }
    }
}
