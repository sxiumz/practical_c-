using System;

namespace PracticalWork2
{
    class Task4_Unsubscribe
    {
        class Test
        {
            public event Action OnAction;

            public void Do()
            {
                OnAction?.Invoke();
            }
        }

        static void Handler()
        {
            Console.WriteLine("Виклик методу");
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 4:");

            Test t = new Test();

            t.OnAction += Handler;
            t.Do();

            t.OnAction -= Handler;
            t.Do();
        }
    }
}