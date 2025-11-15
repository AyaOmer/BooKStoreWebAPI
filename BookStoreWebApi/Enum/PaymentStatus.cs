namespace BookStoreWebApi.Enum
{
    public enum PaymentStatus
    {
        Pending=1,     // Payment created but not yet processed
        Success,     // Payment completed successfully
        Failed,      // Payment attempt failed
        Refunded,    // Payment was refunded
        Cancelled    // User aborted or payment gateway canceled
    }
}
