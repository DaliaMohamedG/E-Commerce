using Shared;
using Shared.DTOs;

namespace Services.Abstructions.Contracts
{
    public interface IProductService
    {
        //GetAllProducts
        Task<PaginateResult<ProductResultDto>> GetAllProductsAsync(ProductQueryParams productQueryParams);
        //GetAllBrands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
        //GetAllTypes
        Task<IEnumerable<TypeRersultDto>> GetAllTypesAsync();
        //GetProductById
        Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
