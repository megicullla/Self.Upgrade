using Self.Upgrade._1point.Tests;

Console.WriteLine("---Тест Thred---\n");
ThredTests.Start();

Console.WriteLine("---Тест Thred Pool---\n");
ThreadPoolTests.Start();

Console.WriteLine("---Тест Async/Await---\n");
await AsyncAwaitTests.Start();

Console.WriteLine("---Тест Mutex---\n");
MutexTests.Start();

Console.WriteLine("---Тест Semaphore---\n");
MutexTests.Start();