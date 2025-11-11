using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Contracts
{
    public interface ISpecification<tEntity, tKey> where tEntity : BaseEntity<tKey>
    {
        public Expression<Func<tEntity, bool>>? criteria { get; }
        List<Expression<Func<tEntity, object>>>? IncludeExpressions { get; }
        Expression<Func<tEntity, object>> OrderBy { get; }
        Expression<Func<tEntity, object>> OrderByDesc { get; }
        #region Pagination
        public int Take { get; }
        public int Skip { get; }
        public bool IsPaginated { get; set; }
        #endregion
    }
}
