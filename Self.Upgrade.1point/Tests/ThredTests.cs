namespace Self.Upgrade._1point.Tests;

public static class ThredTests
{
    public static void Start()
    {
        // Создаем два потока
        Thread thread1 = new Thread(PrintNumbers);
        Thread thread2 = new Thread(PrintLetters);

        // Запускаем потоки
        thread1.Start();
        thread2.Start();

        // Ждем завершения потоков
        thread1.Join();
        thread2.Join();

        Console.WriteLine("Все потоки завершены!\n");
    }

    static void PrintNumbers()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Число: {i}");
            Thread.Sleep(500); // Задержка 500 мс
        }
    }

    static void PrintLetters()
    {
        for (char c = 'A'; c <= 'E'; c++)
        {
            Console.WriteLine($"Буква: {c}");
            Thread.Sleep(500); // Задержка 500 мс
        }
    }
}
