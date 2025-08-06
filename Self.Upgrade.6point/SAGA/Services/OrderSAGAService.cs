using Self.Upgrade._6point.SAGA.Interfaces;

namespace Self.Upgrade._6point.SAGA.Services
{
    public class OrderSAGAService : IOrderService
    {
        public async Task<bool> ReserveInventoryAsync(int orderId, int productId, int quantity)
        {
            Console.WriteLine($"Резервирование {quantity} единиц продукта {productId} для заказа {orderId}");
            // Имитация успешного резервирования
            await Task.Delay(100);
            return true;
        }

        public async Task<bool> CompensateInventoryAsync(int orderId)
        {
            Console.WriteLine($"Отмена резервирования для заказа {orderId}");
            await Task.Delay(100);
            return true;
        }
    }
}
