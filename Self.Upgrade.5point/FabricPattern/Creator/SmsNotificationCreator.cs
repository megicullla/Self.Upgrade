using Self.Upgrade._5point.FabricPattern.Factory;
using Self.Upgrade._5point.FabricPattern.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Self.Upgrade._5point.FabricPattern.Creator
{
    public class SmsNotificationCreator : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new SmsNotification();
        }
    }
}
