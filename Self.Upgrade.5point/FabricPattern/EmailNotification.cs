using Self.Upgrade._5point.FabricPattern.Interface;

namespace Self.Upgrade._5point.FabricPattern
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Отправка уведомления по электронной почте: " + message);
        }
    }
}
