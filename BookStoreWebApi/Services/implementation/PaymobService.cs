using BookStoreWebApi.Enum;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Identity;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BookStoreWebApi.Services.implementation
{
    public class PaymobService : IPaymobService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly IRepositry<Payment> _paymentRepo;
        private readonly IRepositry<Order> _orderRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymobService(IConfiguration config,
            HttpClient httpClient, IRepositry<Payment> paymentRepo, IRepositry<Order> orderRepo, UserManager<ApplicationUser> userManager)
        {
            _config = config;
            _httpClient = httpClient;
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
            _userManager = userManager;
        }
        public async Task<(Payment payment, string redirectUrl)> ProcessPaymentAsync(string userId,int orderId, string paymentMethod )
        {
            var order = await _orderRepo.findAsync(orderId);
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");

            var httpClient = new HttpClient();

            string secretKey = _config["Paymob:SecretKey"] ?? throw new ArgumentException("Paymob secret key not configured");
            string publicKey = _config["Paymob:PublicKey"] ?? throw new ArgumentException("Paymob public key not configured");
            string apiKey = _config["Paymob:ApiKey"]?? throw new ArgumentException("Paymob API key not configured");

            int specialReference = RandomNumberGenerator.GetInt32(1000000, 9999999) + orderId;
            int amountCents = (int)(order.TotalAmount * 100);

            // Example customer billing info (replace with your user data if available)
            var user = await _userManager.FindByIdAsync(userId);
            var billingData = new
            {
                apartment = "N/A",
                first_name = user.FullName,
                last_name = "N/A",
                street = "N/A",
                building = "N/A",
                phone_number = "N/A",
                country = "Egypt",
                email = user.Email,
                floor = "N/A",
                state = user.Address,
                city = "N/A"
            
            };
            var itemsOrder = order.OrderItems.Select(i => new
            {
                name = i.Book.Title,
                amount = i.Price, // price per unit in cents
                description = $"Book: {i.Book.Title}",
                quantity = i.Quantity
            }).ToArray();
            int integrationId = DetermineIntegrationId(paymentMethod);
            var payload = new
            {
                amount = amountCents,
                currency = "EGP",
                payment_methods = new[] { integrationId },
                billing_data = billingData,
                items = itemsOrder,
                customer = new
                {
                    first_name = billingData.first_name,
                    last_name = billingData.last_name,
                    email = billingData.email,
                    extras = new
                    {
                        orderId = order.Id,
                        totalBooks = order.OrderItems.Count,
                        totalAmount = order.TotalAmount
                    }
                },
                special_reference = specialReference,
                expiration = 3600,
                merchant_order_id = specialReference.ToString()
            };
            // START OLD
            //var request = new HttpRequestMessage(HttpMethod.Post, "https://accept.paymob.com/v1/intention/");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Token", secretKey);
            //request.Content = JsonContent.Create(payload);

            //var response = await httpClient.SendAsync(request);
            //var responseContent = await response.Content.ReadAsStringAsync();

            //if (!response.IsSuccessStatusCode)
            //    throw new Exception($"Paymob request failed: {response.StatusCode} - {responseContent}");

            //var resultJson = JsonDocument.Parse(responseContent);
            //var clientSecret = resultJson.RootElement.GetProperty("client_secret").GetString();
            /// End Old
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://accept.paymob.com/v1/intention/");
            request.Headers.Authorization = new AuthenticationHeaderValue("Token", secretKey);
            request.Content = JsonContent.Create(payload);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request, cts.Token);
            }
            catch (HttpRequestException ex)
            {
                // log ex (without secrets) and rethrow or return meaningful error
                throw new Exception("Network error calling Paymob Intention API", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("Paymob request timed out", ex);
            }

            var responseContent = await response.Content.ReadAsStringAsync(cts.Token);

            if (!response.IsSuccessStatusCode)
            {
                // Consider classifying based on (int)response.StatusCode (4xx vs 5xx)
                throw new Exception($"Paymob request failed: {(int)response.StatusCode} - {responseContent}");
            }

            // parse JSON safely
            using var resultJson = JsonDocument.Parse(responseContent);
            if (!resultJson.RootElement.TryGetProperty("client_secret", out var clientSecretElement) ||
                clientSecretElement.ValueKind != JsonValueKind.String)
            {
                throw new Exception("Paymob response missing client_secret");
            }
            string clientSecret = clientSecretElement.GetString()!;

            // Save payment record
            // Save Payment
            var payment = new Payment
            {
                OrderId = orderId,
                Amount = order.TotalAmount,
                PaymentMethod = paymentMethod,
                TransactionId = specialReference.ToString(),
                Status = PaymentStatus.Pending
            };

            await _paymentRepo.addAsync(payment);
            string redirectUrl = $"https://accept.paymob.com/unifiedcheckout/?publicKey={publicKey}&clientSecret={clientSecret}";

            return (payment, redirectUrl);
        }
        public string ComputeHmacSHA512(string data, string secret)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var dataBytes = Encoding.UTF8.GetBytes(data);

            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hash = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public async Task UpdatePaymentStatusAsync(string transactionId, PaymentStatus newStatus)
        {
            var payments = await _paymentRepo.getAllAsync();
            var payment = payments.FirstOrDefault(p => p.TransactionId == transactionId);
            if (payment == null)
                throw new KeyNotFoundException($"Payment with transaction ID {transactionId} not found.");

            payment.Status = newStatus;
            await _paymentRepo.updateAsync(payment);

            // Update related order
            var order = await _orderRepo.findAsync(payment.OrderId);
            if (order == null) return;

            order.Status = newStatus switch
            {
                PaymentStatus.Success => OrderStatus.Paid,
                PaymentStatus.Failed => OrderStatus.Failed,
                PaymentStatus.Refunded => OrderStatus.Cancelled,
                _ => order.Status
            };
            await _orderRepo.updateAsync(order);
        }
        private int DetermineIntegrationId(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "wallet" => int.Parse(_config["Paymob:WalletIntegrationId"]),
                "card" => int.Parse(_config["Paymob:CardIntegrationId"]),
                _ => throw new ArgumentException("Unsupported payment method.")
            };
        }

       
    }
}
