namespace BookStoreWebApi.Enum
{
    public enum OrderStatus
    {
        Pending=1,        // Order created but not yet paid
        Paid,           // Payment succeeded
        Processing,     // Order is being prepared or shipped
        Completed,      // Order fully delivered
        Cancelled,      // User or admin cancelled it
        Failed          // Payment failed or could not be completed
    }
}
