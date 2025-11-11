using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Product_Module;
using Domain.Exceptions;
using Services.Abstructions.Contracts;
using Services.Specification;
using Shared;
using Shared.DTOs;

namespace Services.Implementations
{
    public class ProductServices(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            var brandResult = mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandResult;
        }

        public async Task<PaginateResult<ProductResultDto>> GetAllProductsAsync(ProductQueryParams productQueryParams)
        {
            var repo = unitOfWork.GetRepository<Product, int>();
            var specification = new ProductWithBrandAndTypeSpecification(productQueryParams);
            var products = await repo.GetAllAsync(specification);

            var data = mapper.Map<IEnumerable<Product>, IEnumerable<ProductResultDto>>(products);
            var productCount = products.Count();
            var countSpec = new ProductWithBrandAndTypeSpecification(productQueryParams);
            var TotalCount = await repo.CountAsync(countSpec);

            return new PaginateResult<ProductResultDto>(productQueryParams.PageIndex, productCount, TotalCount, data);
        }

        public async Task<IEnumerable<TypeRersultDto>> GetAllTypesAsync()
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var TypesResult = mapper.Map<IEnumerable<TypeRersultDto>>(Types);
            return TypesResult;
        }

        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            var specification = new ProductWithBrandAndTypeSpecification(id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(specification);
            if (product is null)
            {
                throw new ProductNotFoundException(id);
            }
            var productResult = mapper.Map<ProductResultDto>(product);
            return productResult;
        }
    }
}
