using Self.Upgrade._6point.SAGA;
using Self.Upgrade._6point.SAGA.Services;
using Self.Upgrade._6point.TwoPhaseCommit;
using Self.Upgrade._6point.TwoPhaseCommit.Interfaces;
using Self.Upgrade._6point.TwoPhaseCommit.Services;

Console.WriteLine("---Тест SAGA---\n");
var orderSAGAService = new OrderSAGAService();
var paymentSAGAService = new PaymentSAGAService();
var shippingSAGAService = new ShippingSAGAService();

var saga = new OrderSaga(
    orderSAGAService,
    paymentSAGAService,
    shippingSAGAService,
    orderId: 1,
    productId: 101,
    quantity: 5,
    amount: 100.0m,
    shippingAddress: "ул. Примерная, 123"
);

bool resultSAGA = await saga.ExecuteAsync();
Console.WriteLine($"Результат выполнения саги: {(resultSAGA ? "Успех" : "Неудача")}");

Console.WriteLine();

Console.WriteLine("---Тест Двухфазного коммита---\n");
// Инициализация участников
var orderService = new OrderService(orderId: 1);
var paymentService = new PaymentService(orderId: 1, amount: 100.0m);
var inventoryService = new InventoryService(orderId: 1, productId: 101, quantity: 5);

// Создание координатора
var coordinator = new TransactionCoordinator(new List<ITransactionParticipant>
        {
            orderService,
            paymentService,
            inventoryService
        });

// Выполнение транзакции
bool result = await coordinator.ExecuteAsync();
Console.WriteLine($"Результат транзакции: {(result ? "Успех" : "Неудача")}");