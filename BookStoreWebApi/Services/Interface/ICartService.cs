using BookStoreWebApi.DTO.Cart;
using BookStoreWebApi.DTO.Order;
using BookStoreWebApi.Models;

namespace BookStoreWebApi.Services.Interface
{
    public interface ICartService
    {
        Task<CartDto> GetCartByUserIdAsync(string userId);
        Task AddToCartAsync(string userId, int bookId, int quantity);
        Task RemoveFromCartAsync(string userId,int bookid);
        Task ClearCartAsync(string userId);
        Task<OrderDto> CheckoutAsync(string userId);



    }
}
