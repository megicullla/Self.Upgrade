using Self.Upgrade._5point.DecoratorPattern;
using Self.Upgrade._5point.DecoratorPattern.Decorator;
using Self.Upgrade._5point.DecoratorPattern.Interface;
using Self.Upgrade._5point.FabricPattern.Creator;
using Self.Upgrade._5point.FabricPattern.Factory;
using Self.Upgrade._5point.ObservePattern;

#region Factory
Console.WriteLine("---Тест Фабричного паттерна---\n");

NotificationFactory creator = new EmailNotificationCreator();
creator.Notify("Привет через электронную почту");

creator = new SmsNotificationCreator();
creator.Notify("Привет через SMS");

creator = new PushNotificationCreator();
creator.Notify("Привет через push");
#endregion

#region Decorator
Console.WriteLine("---Тест Декоратор паттерна---\n");
ICoffee coffee = new SimpleCoffee();
Console.WriteLine($"{coffee.GetDescription()} | Стоимость: ${coffee.GetCost()}");

coffee = new MilkDecorator(coffee);
Console.WriteLine($"{coffee.GetDescription()} | Стоимость: ${coffee.GetCost()}");

coffee = new SyrupDecorator(coffee);
Console.WriteLine($"{coffee.GetDescription()} | Стоимость: ${coffee.GetCost()}");
#endregion

#region Observe
Console.WriteLine("---Тест Наблюдатель паттерна---\n");
NewsAgency agency = new NewsAgency();

NewsSubscriber subscriber1 = new NewsSubscriber("Алиса");
NewsSubscriber subscriber2 = new NewsSubscriber("Боб");
NewsSubscriber subscriber3 = new NewsSubscriber("Чарли");

agency.RegisterObserver(subscriber1);
agency.RegisterObserver(subscriber2);
agency.RegisterObserver(subscriber3);

agency.News = "Breaking News: Новый спутник запущен!";

agency.RemoveObserver(subscriber2);

agency.News = "Обновление: Спутник успешно вышел на орбиту!";
#endregion