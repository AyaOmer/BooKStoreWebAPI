using BookStoreWebApi.Enum;
using BookStoreWebApi.Models;

namespace BookStoreWebApi.Services.Interface
{
    public interface IPaymobService
    {
        Task<(Payment payment, string redirectUrl)> ProcessPaymentAsync(string userId, int orderId, string paymentMethod );
        string ComputeHmacSHA512(string data, string secret);
       
        Task UpdatePaymentStatusAsync(string transactionId, PaymentStatus newStatus);
    }
}
