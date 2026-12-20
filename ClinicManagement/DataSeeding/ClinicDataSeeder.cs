using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagement.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string folderPath, ILogger logger,CancellationToken ct = default)
        {
            if(!await dbContext.Clinics.AnyAsync())
            {
                var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"seeded {clinics.Count} Clinic");
            }

            if (!await dbContext.Doctors.AnyAsync())
            {
                var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                logger.LogInformation($"seeded {doctors.Count} doctors");
            }

            if(!await dbContext.Patients.AnyAsync())
            {
                var patients = LoadFromJson<Patient>(folderPath, "patients.json");
                dbContext.Patients.AddRange(patients);
                logger.LogInformation($"seeded {patients.Count} patients");
            }

            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            }
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if(!File.Exists(fullPath)) throw new FileNotFoundException($"Seed data not found : {fullPath}");

            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];

        }
    }
}
