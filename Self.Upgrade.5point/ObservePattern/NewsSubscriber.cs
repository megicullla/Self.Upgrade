using Self.Upgrade._5point.ObservePattern.Interface;

namespace Self.Upgrade._5point.ObservePattern
{
    public class NewsSubscriber : IObserver
    {
        private readonly string _name;

        public NewsSubscriber(string name)
        {
            _name = name;
        }

        public void Update(string news)
        {
            Console.WriteLine($"Подписчик {_name} получил новость: {news}");
        }
    }
}
