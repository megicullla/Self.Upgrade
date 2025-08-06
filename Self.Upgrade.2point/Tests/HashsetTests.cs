namespace Self.Upgrade._2point.Tests;

public static class HashsetTests
{
    public static void Start()
    {
        HashSet<string> cities = new HashSet<string>();

        cities.Add("Москва");
        cities.Add("Санкт-Петербург");
        cities.Add("Москва"); // Дубликат, не добавится
        cities.Add("Казань");

        if (cities.Contains("Москва"))
        {
            Console.WriteLine("Москва найдена в списке!");
        }

        cities.Remove("Казань");

        Console.WriteLine("\nПосещенные города:");
        foreach (var city in cities)
        {
            Console.WriteLine(city);
        }

        HashSet<string> otherCities = new HashSet<string> { "Москва", "Новосибирск", "Екатеринбург" };

        HashSet<string> union = new HashSet<string>(cities);
        union.UnionWith(otherCities);
        Console.WriteLine("\nОбъединение множеств:");
        foreach (var city in union)
        {
            Console.WriteLine(city);
        }

        HashSet<string> intersection = new HashSet<string>(cities);
        intersection.IntersectWith(otherCities);
        Console.WriteLine("\nПересечение множеств:");
        foreach (var city in intersection)
        {
            Console.WriteLine(city);
        }
    }
}
