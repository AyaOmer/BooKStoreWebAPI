using BookStoreWebApi.DTO;
using BookStoreWebApi.Enum;
using BookStoreWebApi.Helpers;
using BookStoreWebApi.Services.implementation;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BookStoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymobService _paymentService;
        private readonly IConfiguration _config;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPaymobService paymobService, ILogger<PaymentsController> logger, IConfiguration config)
        {
            _paymentService = paymobService;
            this._logger = logger;
            _config = config;
        }
        private string GetUserId() => User.FindFirstValue("uid");
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(int orderId, string paymentMethod)
        {
            var userId = GetUserId();
            var (payment, redirectUrl) = await _paymentService.ProcessPaymentAsync(userId, orderId, paymentMethod);
            return Ok(new { paymentId = payment.Id, redirectUrl });
        }
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdatePaymentStatus([FromBody] PaymentStatusUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TransactionId))
                return BadRequest("TransactionId is required.");

            try
            {
                await _paymentService.UpdatePaymentStatusAsync(dto.TransactionId, dto.NewStatus);
                return Ok(new { message = "Payment and Order status updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

            // ===============================
            // 🔵 CLIENT REDIRECT CALLBACK
            // ===============================
            [HttpGet("callback")]
            public async Task<IActionResult> CallbackAsync()
            {
                var query = Request.Query;

                string[] fields = new[]
                {
                "amount_cents", "created_at", "currency", "error_occured", "has_parent_transaction",
                "id", "integration_id", "is_3d_secure", "is_auth", "is_capture", "is_refunded",
                "is_standalone_payment", "is_voided", "order", "owner", "pending",
                "source_data.pan", "source_data.sub_type", "source_data.type", "success"
                };

                var concatenated = new StringBuilder();
                foreach (var field in fields)
                {
                    if (query.TryGetValue(field, out var value))
                        concatenated.Append(value);
                    else
                        return BadRequest($"Missing expected field: {field}");
                }

                string receivedHmac = query["hmac"];
                string calculatedHmac = _paymentService.ComputeHmacSHA512(
                    concatenated.ToString(),
                    _config["Paymob:HMAC"]
                );

                if (!receivedHmac.Equals(calculatedHmac, StringComparison.OrdinalIgnoreCase))
                    return Content(HtmlGenerator.GenerateSecurityHtml(), "text/html");

                // SUCCESS FLAG
                bool.TryParse(query["success"], out bool isSuccess);

                if (isSuccess)
                    return Content(HtmlGenerator.GenerateSuccessHtml(), "text/html");

                return Content(HtmlGenerator.GenerateFailedHtml(), "text/html");
            }

            // ===================================================
            // 🔵 SERVER CALLBACK → THE ONE THAT UPDATES DATABASE
            // ===================================================
            [HttpPost("server-callback")]
            public async Task<IActionResult> ServerCallback([FromBody] JsonElement payload)
            {
                try
                {
                    string receivedHmac = Request.Query["hmac"];
                    string secret = _config["Paymob:HMAC"];

                    if (!payload.TryGetProperty("obj", out var obj))
                        return BadRequest("Missing 'obj' in payload.");

                    // Fields required by Paymob for hashing
                    string[] fields = new[]
                    {
                "amount_cents", "created_at", "currency", "error_occured", "has_parent_transaction",
                "id", "integration_id", "is_3d_secure", "is_auth", "is_capture", "is_refunded",
                "is_standalone_payment", "is_voided", "order.id", "owner", "pending",
                "source_data.pan", "source_data.sub_type", "source_data.type", "success"
            };

                    var concatenated = new StringBuilder();
                    foreach (var field in fields)
                    {
                        string[] parts = field.Split('.');
                        JsonElement current = obj;
                        bool found = true;

                        foreach (var part in parts)
                        {
                            if (current.ValueKind == JsonValueKind.Object && current.TryGetProperty(part, out var next))
                            {
                                current = next;
                            }
                            else
                            {
                                found = false;
                                break;
                            }
                        }

                        if (!found || current.ValueKind == JsonValueKind.Null)
                            concatenated.Append("");
                        else if (current.ValueKind == JsonValueKind.True || current.ValueKind == JsonValueKind.False)
                            concatenated.Append(current.GetBoolean() ? "true" : "false");
                        else
                            concatenated.Append(current.ToString());
                    }

                    string calculatedHmac = _paymentService.ComputeHmacSHA512(concatenated.ToString(), secret);

                    if (!receivedHmac.Equals(calculatedHmac, StringComparison.OrdinalIgnoreCase))
                        return Unauthorized("Invalid HMAC");

                    // Extract merchant_order_id
                    string merchantOrderId = obj.GetProperty("order").GetProperty("merchant_order_id").ToString();

                    bool isSuccess = obj.TryGetProperty("success", out var successElement) && successElement.GetBoolean();

                    // 🔥 Update your database (orders + payments)
                    if (isSuccess)
                        await _paymentService.UpdatePaymentStatusAsync(merchantOrderId, PaymentStatus.Success);
                    else
                        await _paymentService.UpdatePaymentStatusAsync(merchantOrderId, PaymentStatus.Failed);

                    return Ok();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Paymob server callback failed");
                    return StatusCode(500, $"Error: {ex.Message}");
                }
            }
        }

    }


