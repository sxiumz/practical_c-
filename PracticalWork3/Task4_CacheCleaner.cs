using System;
using System.IO;

namespace PracticalWork3
{
    class Task4_CacheCleaner
    {
        public static void Run()
        {
            Console.WriteLine("\nЗавдання 4:");

            string path = "cache";

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Папка cache не знайдена");
                return;
            }

            int count = 0;
            long totalSize = 0;

            var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                FileInfo f = new FileInfo(file);
                totalSize += f.Length;
                f.Delete();
                count++;
            }

            Console.WriteLine($"Видалено файлів: {count}");
            Console.WriteLine($"Загальний розмір: {totalSize} bytes");
        }
    }
}