using ECommerce.Domain.Enitites.Common;

namespace ECommerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specs, TKey id, CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<int> CountAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default);
    }
}
