using Sepetim.Basket.Dtos;

namespace Sepetim.Basket.Services
{
    public interface IBasketService
    {
        Task<BasketTotalDto> GetBasket(string userId);
        Task SaveBasket(BasketTotalDto basketDto);
        Task DeleteBasket(string userId);
    }
}
