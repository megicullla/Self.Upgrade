namespace Self.Upgrade._1point.Tests;

public static class SemaphoreTests
{
    static List<string> sharedList = new List<string>();
    static Semaphore semaphore = new Semaphore(2, 2); // Максимум 2 потока одновременно

    public static void Start()
    {
        // Создаем пять потоков
        Thread[] threads = new Thread[5];
        for (int i = 0; i < threads.Length; i++)
        {
            string threadName = $"Поток {i + 1}";
            threads[i] = new Thread(() => AddToList(threadName));
            threads[i].Start();
        }

        // Ждем завершения всех потоков
        foreach (var thread in threads)
        {
            thread.Join();
        }

        // Выводим содержимое списка
        Console.WriteLine("Содержимое списка:");
        foreach (var item in sharedList)
        {
            Console.WriteLine(item);
        }
    }

    static void AddToList(string threadName)
    {
        // Захватываем семафор
        semaphore.WaitOne();
        try
        {
            Console.WriteLine($"{threadName} вошел в критическую секцию.");
            // Имитация работы
            for (int i = 1; i <= 2; i++)
            {
                sharedList.Add($"{threadName}: Запись {i}");
                Thread.Sleep(500); // Задержка для имитации работы
            }
            Console.WriteLine($"{threadName} покинул критическую секцию.");
        }
        finally
        {
            // Освобождаем семафор
            semaphore.Release();
        }
    }
}
