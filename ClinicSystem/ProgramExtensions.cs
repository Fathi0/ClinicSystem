using ClinicSystem.Contexts;
using ClinicSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
            var pendings = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendings.Count > 0)
            {
                logger.LogInformation($"Applying {pendings.Count} pending migrations");
                await dbcontext.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSedder.SeedAsync(dbcontext, folderPath, logger);
            return app;
        }
    }
}
