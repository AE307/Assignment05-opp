using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment05_opp
{
    internal interface INotificationService
    {
        public void SendNotification(string message, string recipient);
    }
}
