namespace Self.Upgrade._6point.SAGA.Interfaces
{
    public interface IShippingService
    {
        Task<bool> ScheduleShippingAsync(int orderId, string address);
        Task<bool> CancelShippingAsync(int orderId);
    }
}
