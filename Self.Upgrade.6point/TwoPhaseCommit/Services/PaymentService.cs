using Self.Upgrade._6point.TwoPhaseCommit.Interfaces;

namespace Self.Upgrade._6point.TwoPhaseCommit.Services
{
    public class PaymentService : ITransactionParticipant
    {
        private readonly int _orderId;
        private readonly decimal _amount;
        private bool _isPrepared;

        public PaymentService(int orderId, decimal amount)
        {
            _orderId = orderId;
            _amount = amount;
        }

        public async Task<bool> PrepareAsync()
        {
            Console.WriteLine($"PaymentService: Подготовка платежа на сумму {_amount} для заказа {_orderId}");
            await Task.Delay(100);
            // Имитация сбоя для демонстрации отката
            // return false; // Раскомментировать для сценария сбоя
            _isPrepared = true;
            return true;
        }

        public async Task CommitAsync()
        {
            if (!_isPrepared)
                throw new InvalidOperationException("PaymentService: Не подготовлен для фиксации");
            Console.WriteLine($"PaymentService: Фиксация платежа для заказа {_orderId}");
            await Task.Delay(100);
        }

        public async Task RollbackAsync()
        {
            Console.WriteLine($"PaymentService: Откат платежа для заказа {_orderId}");
            _isPrepared = false;
            await Task.Delay(100);
        }
    }
}
