using Domain.Entities;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        //complete, savechangesAsync
        Task<int> saveChangesAsync();
        //2]method return obj from generic repo [entity]
        //new GenericRepo<product,int>
        //new GenericRepo<order,guid>
        //new GenericRepo<user,string>
        IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity:BaseEntity<Tkey>;
    }
}
