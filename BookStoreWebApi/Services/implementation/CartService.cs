using BookStoreWebApi.DataBase;
using BookStoreWebApi.DTO.Cart;
using BookStoreWebApi.DTO.Order;
using BookStoreWebApi.Enum;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookStoreWebApi.Services.implementation
{
    public class CartService : ICartService
    {
        private readonly IRepositry<Cart> _cartRepo;
        private readonly IRepositry<CartItem> _cartItemRepo;

        private readonly IRepositry<Order> _orderRepo;
        private readonly IRepositry<OrderItem> _OrderItemRepo;

        private readonly IRepositry<Book> _bookRepo;
        private readonly AppDbContext _context;


        public CartService(IRepositry<Cart> cartRepo, IRepositry<CartItem> cartItemRepo, IRepositry<Order> orderRepo, IRepositry<OrderItem> orderItemRepo, IRepositry<Book> bookRepo, AppDbContext context)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _orderRepo = orderRepo;
            _OrderItemRepo = orderItemRepo;
            _bookRepo = bookRepo;
            _context = context;
        }
        private async Task<Cart> GetCartEntityByUserIdAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }


        public async Task AddToCartAsync(string userId, int bookId, int quantity)
        {
            var cart = await GetCartEntityByUserIdAsync(userId);
           

            var existItem = cart.Items.FirstOrDefault(b => b.BookId == bookId);
            if (existItem != null)
            {
                existItem.Quantity += quantity;
                await _cartItemRepo.updateAsync(existItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    BookId = bookId,
                    Quantity = quantity
                };
                await _cartItemRepo.addAsync(newItem);
            }
            
        }

        public async Task<OrderDto> CheckoutAsync(string userId)
        {
            var cart = await GetCartEntityByUserIdAsync(userId);
            if (!cart.Items.Any())
                throw new Exception("Your cart is empty.");

            decimal total = 0;
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };
            await _orderRepo.addAsync(order);

            foreach (var cartItem in cart.Items)
            {
                var book = await _bookRepo.findAsync(cartItem.BookId);
                if (book == null) continue;

                var orderItem = new OrderItem
                {
                    BookId = book.BookId,
                    Quantity = cartItem.Quantity,
                    Price = book.Price,
                    OrderId = order.Id
                };
                total += book.Price * cartItem.Quantity;
                await _OrderItemRepo.addAsync(orderItem);
                //order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = total;
            await _orderRepo.updateAsync(order);
            // 🔥 Reload order to avoid duplication
            order = await _orderRepo.findAsync(order.Id);

            // Optional: clear the cart
            // await ClearCartAsync(userId);

            // ✅ Return DTO instead of EF entit
            // Load all book details in one query (avoid calling DB inside a loop)
            var bookIds = order.OrderItems.Select(i => i.BookId).ToList();
            var books = await _bookRepo.getAllAsync();
            var lookup = books.Where(b => bookIds.Contains(b.BookId))
                              .ToDictionary(b => b.BookId, b => b.Title);


            return new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                Items = order.OrderItems.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    BookTitle = lookup.ContainsKey(i.BookId) ? lookup[i.BookId] : "Unknown Book",
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
        }


        public async Task ClearCartAsync(string userId)
        {
            var cart = await GetCartEntityByUserIdAsync(userId);
            foreach (var item in cart.Items.ToList())
            {
                await _cartItemRepo.removeAsync(item);
            }
        }

       


        public async Task RemoveFromCartAsync(string userId, int bookid)
        {
            var cart = await GetCartEntityByUserIdAsync(userId);
            var existItem = cart.Items.FirstOrDefault(b => b.BookId == bookid);
            if (existItem != null)
            {
                await _cartItemRepo.removeAsync(existItem);

            }

        }
        public async Task<CartDto> GetCartByUserIdAsync(string userId)
        {
            var cart = await GetCartEntityByUserIdAsync(userId);

            var cartDto = new CartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    Id = i.Id,
                    BookId = i.BookId,
                    Quantity = i.Quantity,
                    BookTitle = i.Book?.Title
                }).ToList()
            };

            return cartDto;
        }

    }
}
