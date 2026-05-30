using System;
using System.IO;

namespace PracticalWork3
{
    class Task5_CLIAnalyzer
    {
        public static void Run(string path)
        {
            Console.WriteLine("\nЗавдання 5:");

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Невірний шлях");
                return;
            }

            int filesCount = 0;
            int foldersCount = 0;
            long totalSize = 0;
            FileInfo largest = null;

            DirectoryInfo dir = new DirectoryInfo(path);

            foreach (var d in dir.GetDirectories("*", SearchOption.AllDirectories))
                foldersCount++;

            foreach (var f in dir.GetFiles("*", SearchOption.AllDirectories))
            {
                filesCount++;
                totalSize += f.Length;

                if (largest == null || f.Length > largest.Length)
                    largest = f;
            }

            Console.WriteLine($"Folders: {foldersCount}");
            Console.WriteLine($"Files: {filesCount}");
            Console.WriteLine($"Total size: {totalSize / 1024 / 1024} MB");

            if (largest != null)
                Console.WriteLine($"Largest file: {largest.Name}");
        }
    }
}