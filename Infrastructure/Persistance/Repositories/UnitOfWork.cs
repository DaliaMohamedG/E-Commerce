using System.Collections.Concurrent;
using Domain.Contracts;
using Domain.Entities;
using Persistance.Data;

namespace Persistance.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private ConcurrentDictionary<string, object> repository;
        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
            repository = new();

        }
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        => (IGenericRepository<TEntity, Tkey>)repository.GetOrAdd(typeof(TEntity).Name, (_)
            => new GenericRepository<TEntity, Tkey>(_dbContext));

        // return new GenericRepository<TEntity, Tkey>(_dbContext);
        //dictionary=>collection[key,value]
        //Key:numberOfEntity[product]=>string
        //value:object of generic repo
        //product: new GenericRepository<product,int>()

        //var key=typeof(TEntity).Name;
        //if(!repository.ContainsKey(key))
        //    repository[key]=new GenericRepository<TEntity,Tkey>(_dbContext);
        //return(IGenericRepository<TEntity, Tkey>) repository[key];


        public async Task<int> saveChangesAsync()
       => await _dbContext.SaveChangesAsync();
    }
}
