using Sepetim.Basket.Dtos;
using Sepetim.Basket.Settings;
using System.Text.Json;

namespace Sepetim.Basket.Services
{
    public class BasketService : IBasketService
    {
        private readonly RedisService _redisService;

        public BasketService(RedisService redisService)
        {
            _redisService = redisService;
        }

        public async Task DeleteBasket(string userId)
        {
            await _redisService.GetDB().KeyDeleteAsync(userId);
        }

        public async Task<BasketTotalDto> GetBasket(string userId)
        {
            var existBasket = await _redisService.GetDB().StringGetAsync(userId);
            if(string.IsNullOrEmpty(existBasket))
            {
                return null;
            }
            return JsonSerializer.Deserialize<BasketTotalDto>(existBasket);
        }

        public async Task SaveBasket(BasketTotalDto basketDto)
        {
            await _redisService.GetDB().StringSetAsync(basketDto.UserID, JsonSerializer.Serialize(basketDto));
        }
    }
}
