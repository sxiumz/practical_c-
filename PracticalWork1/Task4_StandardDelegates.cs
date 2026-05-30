using System;
using System.Collections.Generic;

namespace PracticalWork1
{
    class Task4_StandardDelegates
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 4:");

            Func<double, double, double> op;

            op = (a, b) => a + b;
            Console.WriteLine(op(4, 2));

            List<string> students = new List<string>()
            {
                "Андрій",
                "Олег",
                "Анна",
                "Ігор"
            };

            var result = students.FindAll(s => s.StartsWith("А"));

            foreach (var name in result)
            {
                Console.WriteLine(name);
            }
        }
    }
}