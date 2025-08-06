using System.Collections.Concurrent;

namespace Self.Upgrade._2point.Tests;

public static class ConcurrentCollectionTests
{
    public static void Start()
    {
        var dictionary = new ConcurrentDictionary<string, int>();

        // Добавление/обновление элементов из разных потоков
        Parallel.For(0, 10, i =>
        {
            dictionary.TryAdd($"Key_{i}", i);
            Console.WriteLine($"Добавлен элемент: Key_{i} = {i}");
        });

        // Обновление значения
        dictionary.AddOrUpdate("Key_5", 1, (key, oldValue) => oldValue + 1);

        // Получение значения
        if (dictionary.TryGetValue("Key_3", out int value))
        {
            Console.WriteLine($"Значение Key_3 = {value}");
        }

        foreach (var item in dictionary)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
        Console.WriteLine($"Всего элементов: {dictionary.Count}\n");
    }

    public static void Start2()
    {
        var stack = new ConcurrentStack<int>();

        // Добавление в стек из нескольких потоков
        Parallel.For(0, 10, i =>
        {
            stack.Push(i);
            Console.WriteLine($"Добавлен в стек: {i}");
        });

        // Извлечение из стека
        Parallel.For(0, 10, i =>
        {
            if (stack.TryPop(out int item))
            {
                Console.WriteLine($"Извлечен из стека: {item}");
            }
        });
    }
}
