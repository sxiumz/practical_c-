using System;

namespace PracticalWork2
{
    class Task6_InteractiveEvent
    {
        class Input
        {
            public event Action<string> OnInput;

            public void Start()
            {
                string text = Console.ReadLine();
                OnInput?.Invoke(text);
            }
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 6:");

            Input input = new Input();

            input.OnInput += (text) =>
            {
                Console.WriteLine("Ви ввели: " + text);
            };

            Console.Write("Введіть щось: ");
            input.Start();
        }
    }
}