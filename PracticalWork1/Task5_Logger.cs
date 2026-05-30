using System;

namespace PracticalWork1
{
    class Logger
    {
        public Action<string> LogHandler;

        public void Log(string message)
        {
            if (LogHandler != null)
            {
                LogHandler(message);
            }
        }
    }

    class Task5_Logger
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 5:");

            Logger logger = new Logger();

            logger.LogHandler = Console.WriteLine;
            logger.Log("Просте повідомлення");

            logger.LogHandler = (msg) =>
            {
                Console.WriteLine(msg.ToUpper());
            };

            logger.Log("ще одне повідомлення");
        }
    }
}