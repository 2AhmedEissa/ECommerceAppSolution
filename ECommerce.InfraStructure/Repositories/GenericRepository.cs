using ECommerce.Application.Specifications;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Enitites.Common;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region GET
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs);

            return await query.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        => await dbContext.Set<TEntity>().FindAsync(id, ct);

        public Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specs, TKey id, CancellationToken ct)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs);
            return query.FirstOrDefaultAsync();
        }
        #endregion
        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public Task<int> CountAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default)
        {
            return SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specs).CountAsync(ct);
        }
    }
}
