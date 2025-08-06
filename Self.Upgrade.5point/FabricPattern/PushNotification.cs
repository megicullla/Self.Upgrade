using Self.Upgrade._5point.FabricPattern.Interface;

namespace Self.Upgrade._5point.FabricPattern
{
    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Отправка push-уведомления: " + message);
        }
    }
}
