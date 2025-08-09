using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session05_OOP.Question03
{
    internal class SmsNotificationService : INotificationService
    {
        public void SendNotification(string rerecipient, string message)
        {
            Console.WriteLine($"This SMS is send to {rerecipient} : '{message}'");
        }
    }
}
