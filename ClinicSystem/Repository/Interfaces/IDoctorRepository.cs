using ClinicSystem.Entites;

namespace ClinicSystem.Repository.Interfaces
{
    public interface IDoctorRepository : IGenaricRepository<Doctor,int>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinic(int id, CancellationToken ct = default);
    }
}
