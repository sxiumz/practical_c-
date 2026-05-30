using System;
using System.Timers;

namespace PracticalWork2
{
    class Task5_TimerEvent
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 5:");

            System.Timers.Timer timer = new System.Timers.Timer(1000);

            timer.Elapsed += (s, e) =>
            {
                Console.WriteLine("Таймер працює...");
            };

            timer.Start();

            Console.WriteLine("Натисни Enter щоб зупинити...");
            Console.ReadLine();

            timer.Stop();
        }
    }
}