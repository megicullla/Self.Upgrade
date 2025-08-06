using Self.Upgrade._6point.SAGA.Interfaces;

namespace Self.Upgrade._6point.SAGA;

public class OrderSaga
{
    private readonly List<SagaStep> _steps = new List<SagaStep>();
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly IShippingService _shippingService;
    private readonly int _orderId;
    private readonly int _productId;
    private readonly int _quantity;
    private readonly decimal _amount;
    private readonly string _shippingAddress;

    public OrderSaga(
        IOrderService orderService,
        IPaymentService paymentService,
        IShippingService shippingService,
        int orderId,
        int productId,
        int quantity,
        decimal amount,
        string shippingAddress)
    {
        _orderService = orderService;
        _paymentService = paymentService;
        _shippingService = shippingService;
        _orderId = orderId;
        _productId = productId;
        _quantity = quantity;
        _amount = amount;
        _shippingAddress = shippingAddress;

        // Определение шагов саги
        _steps.Add(new SagaStep
        {
            Execute = () => _orderService.ReserveInventoryAsync(_orderId, _productId, _quantity),
            Compensate = () => _orderService.CompensateInventoryAsync(_orderId)
        });

        _steps.Add(new SagaStep
        {
            Execute = () => _paymentService.ProcessPaymentAsync(_orderId, _amount),
            Compensate = () => _paymentService.RefundPaymentAsync(_orderId)
        });

        _steps.Add(new SagaStep
        {
            Execute = () => _shippingService.ScheduleShippingAsync(_orderId, _shippingAddress),
            Compensate = () => _shippingService.CancelShippingAsync(_orderId)
        });
    }

    public async Task<bool> ExecuteAsync()
    {
        int currentStep = 0;
        try
        {
            // Выполнение шагов саги
            foreach (var step in _steps)
            {
                bool result = await step.Execute();
                if (!result)
                {
                    throw new Exception($"Шаг {currentStep + 1} не выполнен");
                }
                currentStep++;
            }
            Console.WriteLine("Сага успешно выполнена!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка в шаге {currentStep + 1}: {ex.Message}");
            // Выполнение компенсирующих действий в обратном порядке
            for (int i = currentStep - 1; i >= 0; i--)
            {
                await _steps[i].Compensate();
            }
            return false;
        }
    }
}
