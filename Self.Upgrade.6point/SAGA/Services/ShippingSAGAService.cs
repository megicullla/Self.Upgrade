using Self.Upgrade._6point.SAGA.Interfaces;

namespace Self.Upgrade._6point.SAGA.Services
{
    public class ShippingSAGAService : IShippingService
    {
        public async Task<bool> ScheduleShippingAsync(int orderId, string address)
        {
            Console.WriteLine($"Планирование доставки для заказа {orderId} по адресу {address}");
            await Task.Delay(100);
            return true;
        }

        public async Task<bool> CancelShippingAsync(int orderId)
        {
            Console.WriteLine($"Отмена доставки для заказа {orderId}");
            await Task.Delay(100);
            return true;
        }
    }
}
