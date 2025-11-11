using Domain.Contracts;
using Domain.Entities;

namespace Services.Specification
{
    public static class SpecificationEvaluation
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> inputQuery, ISpecification<TEntity, Tkey> specification) where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery;
            if (specification.criteria is not null)
            {
                query = query.Where(specification.criteria);
            }
            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy);
            if (specification.OrderByDesc is not null)
                query = query.OrderByDescending(specification.OrderByDesc);
            if (specification.IsPaginated)
                query = query.Skip(specification.Skip).Take(specification.Take);
            return query;
        }
    }
}
