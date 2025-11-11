using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Services.Abstructions.Contracts;

namespace Services.Implementations
{
    public class ServiceManager(
      IUnitOfWork unitOfWork,
      IMapper mapper,
      IBasketRepository basketRepository,
      UserManager<ApplicationUser> userManager,
      IConfiguration configuration) : IServiceManager
    {
        private readonly Lazy<IProductService> ProductService = new Lazy<IProductService>(() => new ProductServices(unitOfWork, mapper));
        private readonly Lazy<IBasketService> basketService = new Lazy<IBasketService>(() => new BasketServices(basketRepository, mapper));
        private readonly Lazy<IAuthenticationService> authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(userManager, configuration));

        public IBasketService BasketService => basketService.Value;
        public IAuthenticationService AuthenticationService => authenticationService.Value;
        IProductService IServiceManager.ProductService => ProductService.Value;
    }

}
