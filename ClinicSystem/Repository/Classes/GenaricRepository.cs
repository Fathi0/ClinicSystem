using ClinicSystem.Contexts;
using ClinicSystem.Entites;
using ClinicSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicSystem.Repository.Classes
{
    public class GenaricRepository<TEntity, Tkey>(ClinicDbContext dbContext) : IGenaricRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(expression, ct);
        }
    }
}
