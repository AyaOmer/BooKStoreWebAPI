using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookStoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IBookServices _bookServices;


        public CartController(ICartService cartService, IBookServices bookServices)
        {
            _cartService = cartService;
            _bookServices = bookServices;
        }
        private string GetUserId() => User.FindFirstValue("uid");

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserId(); // 🔥 your existing method to get logged-in user

            try
            {
                await _cartService.ClearCartAsync(userId);
                return Ok(new { message = "Cart cleared successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet]
        public async Task<ActionResult<Cart>> GetCart()
        {
            var userId = GetUserId();
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            return Ok(cart);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(int bookId, int quantity = 1)
        {
            var book = await _bookServices.GetBookByIdAsync(bookId);
            if (book == null)
                return NotFound($"Book with ID {bookId} not found.");

            var userId = GetUserId();
            await _cartService.AddToCartAsync(userId, bookId, quantity);
            return Ok("Item added to cart");
        }

        [HttpDelete("remove/{bookId}")]
        public async Task<IActionResult> RemoveFromCart(int bookId)
        {
            var userId = GetUserId();
            await _cartService.RemoveFromCartAsync(userId, bookId);
            return Ok("Item removed from cart");
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<Order>> Checkout()
        {
            var userId = GetUserId();
            var order = await _cartService.CheckoutAsync(userId);
            return Ok(order);
        }
    }
}
