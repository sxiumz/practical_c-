using System;

namespace PracticalWork1
{
    class Task2_Notifications
    {
        delegate void NotificationHandler(string message);

        static void SendEmail(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }

        static void SendSMS(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 2:");

            NotificationHandler handler = SendEmail;
            handler += SendSMS;

            handler("Привіт!");
        }
    }
}