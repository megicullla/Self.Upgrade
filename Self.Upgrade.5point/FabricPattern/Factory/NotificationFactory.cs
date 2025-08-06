using Self.Upgrade._5point.FabricPattern.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Self.Upgrade._5point.FabricPattern.Factory
{
    public abstract class NotificationFactory
    {
        public abstract INotification CreateNotification();

        public void Notify(string message)
        {
            INotification notification = CreateNotification();
            notification.Send(message);
        }
    }
}
