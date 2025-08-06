using Self.Upgrade._5point.ObservePattern.Interface;

namespace Self.Upgrade._5point.ObservePattern
{
    public class NewsAgency : ISubject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        private string _news;

        public string News
        {
            get => _news;
            set
            {
                _news = value;
                NotifyObservers();
            }
        }

        public void RegisterObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_news);
            }
        }
    }
}
