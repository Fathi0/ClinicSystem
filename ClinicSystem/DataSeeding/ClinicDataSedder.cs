using ClinicSystem.Contexts;
using ClinicSystem.Entites;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicSystem.DataSeeding
{
    public class ClinicDataSedder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string folderPath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync())
            {
                var clincs = LoadFromJson<Clinic>(folderPath, "clinics.json");
                dbContext.Clinics.AddRange(clincs);
                logger.LogInformation($"Seeded {clincs.Count} Clinic");
            }
            if(!await dbContext.Doctors.AnyAsync())
            {
                var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                logger.LogInformation($"Seeded {doctors.Count} Doctor");

            }
            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            }
        }
        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath)) throw new FileNotFoundException($"Seed file not found: {fullPath}");
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
        }
    }
}
