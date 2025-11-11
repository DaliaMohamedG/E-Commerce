using Domain.Contracts;
using Domain.Entities;
using Persistance.Data;
using Services.Specification;

namespace Persistance.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : Domain.Contracts.IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
            => await dbContext.Set<TEntity>().AddAsync(entity);

        public void Delete(TEntity entity)
            => dbContext.Set<TEntity>().Remove(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
       => asNoTracking ? await dbContext.Set<TEntity>().AsNoTracking().ToListAsync() : await dbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey id)
                => await dbContext.Set<TEntity>().FindAsync(id);
        public void Update(TEntity entity)
            => dbContext.Set<TEntity>().Update(entity);

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluation.CreateQuery(dbContext.Set<TEntity>(), specification).CountAsync();
        }
        #region With Specifications
        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluation.CreateQuery(dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluation.CreateQuery(dbContext.Set<TEntity>(), specification).ToListAsync();
        }
        #endregion
    }
}
