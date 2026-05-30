using System;
using System.IO;
using System.Text;

namespace PracticalWork3
{
    class Task1_FileAnalyzer
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 1: Аналіз текстового файлу ===");

            string path = "story.txt";
            string reportPath = "report.txt";

            if (!File.Exists(path))
            {
                Console.WriteLine("❌ Файл story.txt не знайдено!");
                return;
            }

            int lines = 0;
            int words = 0;
            int charsCount = 0;

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lines++;
                    words += line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                    charsCount += line.Length;
                }
            }

            // красивий звіт
            string report =
$@"===== TEXT ANALYSIS REPORT =====
File: {path}

Lines: {lines}
Words: {words}
Characters: {charsCount}

Generated: {DateTime.Now}
================================";

            // запис у файл (UTF-8)
            File.WriteAllText(reportPath, report, Encoding.UTF8);

            // вивід у консоль
            Console.WriteLine("\n--- Результат ---");
            Console.WriteLine($" Файл: {path}");
            Console.WriteLine($" Рядків: {lines}");
            Console.WriteLine($" Слів: {words}");
            Console.WriteLine($" Символів: {charsCount}");

            Console.WriteLine($"\n Звіт збережено у файл: {reportPath}");
        }
    }
}