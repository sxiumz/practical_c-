using System;
using System.Collections.Generic;
using System.Text.Json;

namespace PracticalWork4
{
    class Inventory
    {
        public List<string> Items { get; set; }
    }

    class Player
    {
        public string Name { get; set; }
        public Inventory Inventory { get; set; }
    }

    class Task6_NestedObjects
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Nested ===");

            var player = new Player
            {
                Name = "Hero",
                Inventory = new Inventory { Items = new List<string> { "Sword", "Shield" } }
            };

            string json = JsonSerializer.Serialize(player, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);

            var back = JsonSerializer.Deserialize<Player>(json);

            back.Inventory ??= new Inventory();

            Console.WriteLine("OK");
        }
    }
}