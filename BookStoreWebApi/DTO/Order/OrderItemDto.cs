namespace BookStoreWebApi.DTO.Order
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public string? BookTitle { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
