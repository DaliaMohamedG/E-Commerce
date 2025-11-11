using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using Services.Abstructions.Contracts;
using Shared;
using Shared.DTOs;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Cashe]
    public class ProductsController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PaginateResult<ProductResultDto>>> GetAllProductsAsync([FromQuery] ProductQueryParams productQueryParams)
            => Ok(await serviceManager.ProductService.GetAllProductsAsync(productQueryParams));

        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
            => Ok(await serviceManager.ProductService.GetAllBrandsAsync());

        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeRersultDto>>> GetAllTypesAsync()
            => Ok(await serviceManager.ProductService.GetAllTypesAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
            => Ok(await serviceManager.ProductService.GetProductByIdAsync(id));
    }
}
