using Microsoft.AspNetCore.Mvc;
using Services.Abstructions.Contracts;
using Shared.DTOs.BasketDto;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket(string key)
        {
            var bskt = await serviceManager.BasketService.GetBasketAysnc(key);
            return Ok(bskt);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basketDto)
        {
            var bskt = await serviceManager.BasketService.CreateOrUpdateBasketAsync(basketDto);
            return Ok(bskt);
        }
        [HttpDelete("{key}")]
        public async Task<ActionResult<bool>> DeleteBasket(string key)
        {
            var res = await serviceManager.BasketService.DeleteBasketAsync(key);
            return Ok(res);
        }
    }
}
