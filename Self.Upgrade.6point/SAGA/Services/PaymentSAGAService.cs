using Self.Upgrade._6point.SAGA.Interfaces;

namespace Self.Upgrade._6point.SAGA.Services
{
    public class PaymentSAGAService : IPaymentService
    {
        public async Task<bool> ProcessPaymentAsync(int orderId, decimal amount)
        {
            Console.WriteLine($"Обработка платежа на сумму {amount} для заказа {orderId}");
            // Имитация сбоя на этапе платежа
            await Task.Delay(100);
            throw new Exception("Ошибка обработки платежа");
            // return true; // Раскомментировать для успешного сценария
        }

        public async Task<bool> RefundPaymentAsync(int orderId)
        {
            Console.WriteLine($"Возврат платежа для заказа {orderId}");
            await Task.Delay(100);
            return true;
        }
    }
}
