using Domain.Entities.Product_Module;
using Shared;
using Shared.ENums;

namespace Services.Specification
{
    public class ProductWithBrandAndTypeSpecification : BaseSpecifications<Product, int>
    {
        public ProductWithBrandAndTypeSpecification(ProductQueryParams productQueryParams)
            : base(p =>
                (!productQueryParams.BrandId.HasValue || p.BrandId == productQueryParams.BrandId) &&
                (!productQueryParams.TypeId.HasValue || p.TypeId == productQueryParams.TypeId) &&
                (string.IsNullOrEmpty(productQueryParams.SearchValue) ||
                 p.Name.ToLower().Contains(productQueryParams.SearchValue.ToLower()))
            )
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            ApplyPagination(productQueryParams.PageSize, productQueryParams.PageIndex);

            switch (productQueryParams.SortingOptions)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                default:
                    break;
            }
        }

        public ProductWithBrandAndTypeSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
    }
}
