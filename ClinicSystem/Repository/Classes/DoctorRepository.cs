using ClinicSystem.Contexts;
using ClinicSystem.Entites;
using ClinicSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Repository.Classes
{
    public class DoctorRepository(ClinicDbContext dbContext) : GenaricRepository<Doctor, int>(dbContext), IDoctorRepository
    {
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await dbContext.Doctors.AsNoTracking().Include(D => D.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinic(int id, CancellationToken ct = default)
        {
            return await dbContext.Doctors.Include(D => D.Clinic).FirstOrDefaultAsync(D => D.Id == id);
        }
    }
}
