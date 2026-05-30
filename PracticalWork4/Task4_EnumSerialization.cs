using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PracticalWork4
{
    enum OrderStatus
    {
        Pending,
        Processing,
        Completed
    }

    class Order
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
    }

    class Task4_EnumSerialization
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Enum ===");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            var order = new Order { Id = 1, Status = OrderStatus.Completed };

            string json = JsonSerializer.Serialize(order, options);
            Console.WriteLine(json);

            var back = JsonSerializer.Deserialize<Order>(json, options);
            Console.WriteLine(back.Status);
        }
    }
}