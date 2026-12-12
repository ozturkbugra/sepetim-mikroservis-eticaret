using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sepetim.Basket.Dtos;
using Sepetim.Basket.LoginServices;
using Sepetim.Basket.Services;

namespace Sepetim.Basket.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;
        private readonly ILoginService _loginService;

        public BasketsController(IBasketService basketService, ILoginService loginService)
        {
            _basketService = basketService;
            _loginService = loginService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyBasketDetail()
        {
            var userId = _loginService.GetUserID;
            var basket = await _basketService.GetBasket(userId);
            if (basket == null)
            {
                return NotFound();
            }
            return Ok(basket);
        }

        [HttpPost]
        public async Task<IActionResult> SaveMyBasket(BasketTotalDto basketDto)
        {
            var userId = _loginService.GetUserID;
            basketDto.UserID = userId;
            await _basketService.SaveBasket(basketDto);
            return Ok("Sepetteki değişiklikler kaydedildi");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMyBasket()
        {
            var userId = _loginService.GetUserID;
            await _basketService.DeleteBasket(userId);
            return Ok("Sepetiniz silindi");
        }
    }
}
