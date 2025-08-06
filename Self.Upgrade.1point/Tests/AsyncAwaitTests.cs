namespace Self.Upgrade._1point.Tests;

public static class AsyncAwaitTests
{
    public static async Task Start()
    {
        // Запускаем задачи
        Task task1 = PrintNumbersAsync();
        Task task2 = PrintLettersAsync();

        // Ждем завершения всех задач
        await Task.WhenAll(task1, task2);

        Console.WriteLine("Все задачи завершены!\n");
    }

    static async Task PrintNumbersAsync()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Число: {i}");
            await Task.Delay(500); // Асинхронная задержка
        }
    }

    static async Task PrintLettersAsync()
    {
        for (char c = 'A'; c <= 'E'; c++)
        {
            Console.WriteLine($"Буква: {c}");
            await Task.Delay(500); // Асинхронная задержка
        }
    }
}
