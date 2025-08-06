namespace Self.Upgrade._6point.SAGA.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(int orderId, decimal amount);
        Task<bool> RefundPaymentAsync(int orderId);
    }
}
