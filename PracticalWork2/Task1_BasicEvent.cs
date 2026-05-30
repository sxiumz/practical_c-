using System;

namespace PracticalWork2
{
    class Task1_BasicEvent
    {
        class Button
        {
            public event Action OnClick;

            public void Click()
            {
                if (OnClick != null)
                    OnClick();
            }
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 1:");

            Button btn = new Button();

            btn.OnClick += () =>
            {
                Console.WriteLine("Кнопка натиснута!");
            };

            btn.Click();
        }
    }
}