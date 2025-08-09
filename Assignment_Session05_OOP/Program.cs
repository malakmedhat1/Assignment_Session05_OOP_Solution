using Assignment_Session05_OOP.Question01;
using Assignment_Session05_OOP.Question02;
using Assignment_Session05_OOP.Question03;
using System;
using System.Data;
using System.Net;
using System.Threading;

namespace Assignment_Session05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------- Welcome To OOP Assignment 05!! -----------------");

            Console.WriteLine("-------------------- Question01!! -----------------");

            #region Question01
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo.
            //Create two interfaces, ICircle and IRectangle, that inherit from IShape.
            //Implement these interfaces in classes Circle and Rectangle.
            //Test your implementation by creating instances of both classes and displaying their shape information.

            Circle circle = new Circle();
            circle.Area = 314; 
            circle.DisplayShapeInfo();

            Rectangle rectangle = new Rectangle();
            rectangle.Area = 200;
            rectangle.DisplayShapeInfo();

            #endregion

            Console.WriteLine("-------------------- Question02!! -----------------");

            #region Question02
            //In this example, 
            //1 - We start by defining the IAuthenticationService interface with two methods:
            //      AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class implements this interface
            //      and provides the specific implementation for these methods.
            //2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username
            //      and password with the stored credentials.It returns true if the user is authenticated and false otherwise.
            //      The AuthorizeUser method checks if the user with the given username has the specified role.It returns true
            //      if the user is authorized and false otherwise.
            //3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it
            //      to the authService variable of type IAuthenticationService.We then call the AuthenticateUser and
            //      AuthorizeUser methods using this interface reference.

            IAuthenticationService authService = new BasicAuthenticationService();
            string username = "admin";
            string password = "password123";
            string role = "Administrator";

            bool isAuthenticated = authService.AuthenticateUser(username, password);
            bool isAuthorized = authService.AuthorizeUser(username, role);
            if (isAuthenticated)
            {
                Console.WriteLine($"{username} is authenticated.");
                if (isAuthorized)
                    Console.WriteLine($"{username} is authorized as {role}.");
                else
                    Console.WriteLine($"{username} is not authorized as {role}.");
            }
            else
                Console.WriteLine($"{username} authentication failed.");

            #endregion

            Console.WriteLine("-------------------- Question03!! -----------------");

            #region Question03
            //1-we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
            //2 - We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, which implement the INotificationService interface.
            //3-In each implementation, we provide the logic to send notifications through the respective communication channel:
            //4-The EmailNotificationService class simulates sending an email by outputting a message to the console.
            //5-The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
            //6-The PushNotificationService class simulates sending a push notification by outputting a message to the console.
            //7-In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.

            INotificationService emailService = new EmailNotificationService();
            emailService.SendNotification("Omar@example.com", "Hello, this is an email notification!");

            INotificationService smsService = new SmsNotificationService();
            smsService.SendNotification("+1234567890", "Hello, this is an SMS notification!");

            INotificationService pushService = new PushNotificationService();
            pushService.SendNotification("FatimaDeviceID", "Hello, this is a push notification!");

            #endregion


            Console.WriteLine("-------------------- End of OOP Assignment 05!! -----------------");
        }
    }
}
