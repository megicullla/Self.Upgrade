using Self.Upgrade._4point.Tests;

Console.WriteLine("---Тест Жадной загрузки---\n");
EagerloadingTests.Start();

Console.WriteLine("---Тест Явной загрузки---\n");
ExplicitloadingTests.Start();

Console.WriteLine("---Тест Ленивой загрузки---\n");
LazyloadingTests.Start();

Console.WriteLine("---Тест AsnoTracking---\n");
AsNoTrackingTests.Start();
