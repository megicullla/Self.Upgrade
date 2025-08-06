namespace Self.Upgrade._1point.Tests;

public static class MutexTests
{
    static List<string> sharedList = new List<string>();
    static Mutex mutex = new Mutex(); // Создаем мьютекс

    public static void Start()
    {
        // Создаем три потока
        Thread thread1 = new Thread(() => AddToList("Поток 1"));
        Thread thread2 = new Thread(() => AddToList("Поток 2"));
        Thread thread3 = new Thread(() => AddToList("Поток 3"));

        // Запускаем потоки
        thread1.Start();
        thread2.Start();
        thread3.Start();

        // Ждем завершения потоков
        thread1.Join();
        thread2.Join();
        thread3.Join();

        // Выводим содержимое списка
        Console.WriteLine("Содержимое списка:");
        foreach (var item in sharedList)
        {
            Console.WriteLine(item);
        }
    }

    static void AddToList(string threadName)
    {
        // Захватываем мьютекс
        mutex.WaitOne();
        try
        {
            Console.WriteLine($"{threadName} вошел в критическую секцию.");
            // Имитация работы
            for (int i = 1; i <= 3; i++)
            {
                sharedList.Add($"{threadName}: Запись {i}");
                Thread.Sleep(500); // Задержка для имитации работы
            }
            Console.WriteLine($"{threadName} покинул критическую секцию.");
        }
        finally
        {
            // Освобождаем мьютекс
            mutex.ReleaseMutex();
        }
    }
}
