namespace Self.Upgrade._6point.SAGA.Interfaces
{
    public interface IOrderService
    {
        Task<bool> ReserveInventoryAsync(int orderId, int productId, int quantity);
        Task<bool> CompensateInventoryAsync(int orderId);
    }
}
