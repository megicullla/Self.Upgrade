namespace Self.Upgrade._1point.Tests;

public static class ThreadPoolTests
{
    public static void Start()
    {
        // Добавляем задачи в пул потоков
        ThreadPool.QueueUserWorkItem(PrintNumbers, "Поток 1");
        ThreadPool.QueueUserWorkItem(PrintLetters, "Поток 2");

        // Даем время пулу потоков на выполнение задач
        Thread.Sleep(3000);

        Console.WriteLine("Все задачи в пуле потоков завершены!\n");
    }

    static void PrintNumbers(object state)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{state}: Число {i}");
            Thread.Sleep(500);
        }
    }

    static void PrintLetters(object state)
    {
        for (char c = 'A'; c <= 'E'; c++)
        {
            Console.WriteLine($"{state}: Буква {c}");
            Thread.Sleep(500);
        }
    }
}
