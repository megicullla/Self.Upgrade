using Self.Upgrade._5point.FabricPattern.Interface;

namespace Self.Upgrade._5point.FabricPattern
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Отправка SMS-уведомления: " + message);
        }
    }
}
