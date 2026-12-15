using ClinicManagement.Contexts;
using ClinicManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Writers;

namespace ClinicManagement
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app) {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pendings = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if(pendings.Count > 0)
            {
                logger.LogInformation($"Applying {pendings.Count} pending migrations");
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

            await ClinicDataSeeder.SeedAsync(dbContext, folderPath, logger);

            return app;
        }
    }
}
