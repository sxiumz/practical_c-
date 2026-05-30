using System;
using System.Text.Json;

namespace PracticalWork4
{
    class Task8_ErrorHandling
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Error Handling ===");

            string badJson = "{ bad json }";

            try
            {
                var obj = JsonSerializer.Deserialize<object>(badJson);
            }
            catch (JsonException)
            {
                Console.WriteLine("❌ Помилка JSON! Дані пошкоджені.");
            }
        }
    }
}