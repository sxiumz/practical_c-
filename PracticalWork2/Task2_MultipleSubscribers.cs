using System;

namespace PracticalWork2
{
    class Task2_MultipleSubscribers
    {
        class Alarm
        {
            public event Action OnAlarm;

            public void Start()
            {
                OnAlarm?.Invoke();
            }
        }

        static void Method1()
        {
            Console.WriteLine("Сигнал 1");
        }

        static void Method2()
        {
            Console.WriteLine("Сигнал 2");
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 2:");

            Alarm alarm = new Alarm();

            alarm.OnAlarm += Method1;
            alarm.OnAlarm += Method2;

            alarm.Start();
        }
    }
}