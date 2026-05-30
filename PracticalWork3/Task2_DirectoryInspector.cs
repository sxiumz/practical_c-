using System;
using System.IO;

namespace PracticalWork3
{
    class Task2_DirectoryInspector
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 2:");

            string path = "."; 

            DirectoryInfo dir = new DirectoryInfo(path);

            Console.WriteLine("Папки:");
            foreach (var d in dir.GetDirectories())
            {
                Console.WriteLine(d.Name);
            }

            Console.WriteLine("\nФайли:");
            foreach (var f in dir.GetFiles())
            {
                Console.WriteLine($"{f.Name} | {f.Length} bytes | {f.CreationTime}");
            }
        }
    }
}