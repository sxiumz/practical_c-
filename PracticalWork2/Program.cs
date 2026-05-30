using PracticalWork2;
using System;

namespace PracticalWork2
{
    class Program
    {
        static void Main(string[] args)
        {
            Task1_BasicEvent.Run();
            Task2_MultipleSubscribers.Run();
            Task3_CustomEventArgs.Run();
            Task4_Unsubscribe.Run();
            Task5_TimerEvent.Run();
            Task6_InteractiveEvent.Run();
        }
    }
}