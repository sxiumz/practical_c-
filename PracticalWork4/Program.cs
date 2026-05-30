using PracticalWork4;
using System;
using System.Text;

namespace PracticalWork4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Task1_TaskTracker.Run();
            Task2_Students.Run();
            Task3_CycleFix.Run();
            Task4_EnumSerialization.Run();
            Task5_Polymorphism.Run();
            Task6_NestedObjects.Run();
            Task7_Versioning.Run();
            Task8_ErrorHandling.Run();
        }
    }
}