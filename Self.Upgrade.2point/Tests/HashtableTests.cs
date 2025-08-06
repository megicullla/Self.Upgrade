using System.Collections;

namespace Self.Upgrade._2point.Tests;

public static class HashtableTests
{
    public static void Start()
    {
        Hashtable students = new Hashtable();

        students.Add(1, "Алексей");
        students.Add(2, "Мария");
        students.Add(3, "Иван");

        Console.WriteLine("Студент с ID 2: " + students[2]);

        if (students.ContainsKey(1))
        {
            Console.WriteLine("Студент с ID 1 найден: " + students[1]);
        }

        students[2] = "Марина";

        students.Remove(3);

        Console.WriteLine("\nВсе студенты:");
        foreach (DictionaryEntry entry in students)
        {
            Console.WriteLine($"ID: {entry.Key}, Имя: {entry.Value}");
        }
    }
}
