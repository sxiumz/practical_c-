using System;
using System.Text.Json;

namespace PracticalWork4
{
    class PlayerV2
    {
        public string Name { get; set; }
        public int Level { get; set; } = 1;
    }

    class Task7_Versioning
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Versioning ===");

            string oldJson = "{\"Name\":\"Hero\"}";

            var player = JsonSerializer.Deserialize<PlayerV2>(oldJson);

            Console.WriteLine($"{player.Name} lvl {player.Level}");
        }
    }
}