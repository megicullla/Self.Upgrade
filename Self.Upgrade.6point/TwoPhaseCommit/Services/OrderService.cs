using Self.Upgrade._6point.TwoPhaseCommit.Interfaces;

namespace Self.Upgrade._6point.TwoPhaseCommit.Services
{
    public class OrderService : ITransactionParticipant
    {
        private readonly int _orderId;
        private bool _isPrepared;

        public OrderService(int orderId)
        {
            _orderId = orderId;
        }

        public async Task<bool> PrepareAsync()
        {
            Console.WriteLine($"OrderService: Подготовка заказа {_orderId}");
            await Task.Delay(100); // Имитация работы
            _isPrepared = true;
            return true;
        }

        public async Task CommitAsync()
        {
            if (!_isPrepared)
                throw new InvalidOperationException("OrderService: Не подготовлен для фиксации");
            Console.WriteLine($"OrderService: Фиксация заказа {_orderId}");
            await Task.Delay(100);
        }

        public async Task RollbackAsync()
        {
            Console.WriteLine($"OrderService: Откат заказа {_orderId}");
            _isPrepared = false;
            await Task.Delay(100);
        }
    }
}
