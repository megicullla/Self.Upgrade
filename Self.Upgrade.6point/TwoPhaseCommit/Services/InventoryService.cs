using Self.Upgrade._6point.TwoPhaseCommit.Interfaces;

namespace Self.Upgrade._6point.TwoPhaseCommit.Services
{
    public class InventoryService : ITransactionParticipant
    {
        private readonly int _orderId;
        private readonly int _productId;
        private readonly int _quantity;
        private bool _isPrepared;

        public InventoryService(int orderId, int productId, int quantity)
        {
            _orderId = orderId;
            _productId = productId;
            _quantity = quantity;
        }

        public async Task<bool> PrepareAsync()
        {
            Console.WriteLine($"InventoryService: Резервирование {_quantity} единиц продукта {_productId} для заказа {_orderId}");
            await Task.Delay(100);
            _isPrepared = true;
            return true;
        }

        public async Task CommitAsync()
        {
            if (!_isPrepared)
                throw new InvalidOperationException("InventoryService: Не подготовлен для фиксации");
            Console.WriteLine($"InventoryService: Фиксация резервирования для заказа {_orderId}");
            await Task.Delay(100);
        }

        public async Task RollbackAsync()
        {
            Console.WriteLine($"InventoryService: Откат резервирования для заказа {_orderId}");
            _isPrepared = false;
            await Task.Delay(100);
        }
    }
}
