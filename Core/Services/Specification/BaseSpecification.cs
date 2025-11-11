using System.Linq.Expressions;
using Domain.Contracts;
using Domain.Entities;

namespace Services.Specification
{
    public abstract class BaseSpecifications<TEntity, Tkey> : ISpecification<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        public BaseSpecifications(Expression<Func<TEntity, bool>> criteriaExpression)
        {
            criteria = criteriaExpression;
        }
        public Expression<Func<TEntity, bool>>? criteria { get; private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByAc) => OrderBy = OrderByAc;

        public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }

        #region Pagination
        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; set; }
        protected void ApplyPagination(int pageSize, int pageIndex)
        {
            IsPaginated = true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }
        #endregion

        protected void AddOrderByDesc(Expression<Func<TEntity, object>> OrderByDsc) => OrderByDesc = OrderByDsc;

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpressions)
        {
            IncludeExpressions.Add(includeExpressions);
        }

    }
}
