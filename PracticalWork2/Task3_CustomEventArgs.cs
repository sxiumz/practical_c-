using System;

namespace PracticalWork2
{
    class Task3_CustomEventArgs
    {
        class MyEventArgs : EventArgs
        {
            public string Message { get; set; }
        }

        class Sender
        {
            public event EventHandler<MyEventArgs> OnSend;

            public void Send(string msg)
            {
                OnSend?.Invoke(this, new MyEventArgs { Message = msg });
            }
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 3:");

            Sender sender = new Sender();

            sender.OnSend += (s, e) =>
            {
                Console.WriteLine("Отримано: " + e.Message);
            };

            sender.Send("Привіт");
        }
    }
}