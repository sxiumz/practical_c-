using System;
using System.IO;

namespace PracticalWork3
{
    class Task3_LargestFile
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 3:");

            string path = ".";

            DirectoryInfo dir = new DirectoryInfo(path);
            FileInfo largest = null;

            foreach (var file in dir.GetFiles("*", SearchOption.AllDirectories))
            {
                if (largest == null || file.Length > largest.Length)
                {
                    largest = file;
                }
            }

            if (largest != null)
            {
                Console.WriteLine($"Name: {largest.Name}");
                Console.WriteLine($"Size: {largest.Length}");
                Console.WriteLine($"Path: {largest.FullName}");
            }
        }
    }
}