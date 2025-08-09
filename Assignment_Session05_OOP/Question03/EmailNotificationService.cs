using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session05_OOP.Question03
{
    internal class EmailNotificationService : INotificationService
    {
        public void SendNotification(string rerecipient, string message)
        {
            Console.WriteLine($"This Email is send to {rerecipient} : '{message}'");
        }
    }
}
