using BookStoreWebApi.Enum;

namespace BookStoreWebApi.DTO
{
    public class PaymentStatusUpdateDto
    {
        public string TransactionId { get; set; }
        public PaymentStatus NewStatus { get; set; }
    }

}
