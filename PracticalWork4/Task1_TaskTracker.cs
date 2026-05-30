using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PracticalWork4
{
    class TaskItem
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }

    class Task1_TaskTracker
    {
        static string file = "tasks.json";
        static List<TaskItem> tasks = new List<TaskItem>();

        public static void Run()
        {
            Console.WriteLine("\n=== Task Tracker ===");

            Load();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1. Додати задачу");
                Console.WriteLine("2. Змінити статус");
                Console.WriteLine("3. Показати всі");
                Console.WriteLine("4. Вихід");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Назва: ");
                        tasks.Add(new TaskItem { Title = Console.ReadLine() });
                        break;

                    case "2":
                        Show();
                        Console.Write("Номер: ");
                        int i = int.Parse(Console.ReadLine());
                        tasks[i].IsCompleted = !tasks[i].IsCompleted;
                        break;

                    case "3":
                        Show();
                        break;

                    case "4":
                        Save();
                        running = false;
                        break;
                }
            }
        }

        static void Show()
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i}. {tasks[i].Title} [{(tasks[i].IsCompleted ? "✔" : "✘")}]");
            }
        }

        static void Save()
        {
            var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(file, json);
        }

        static void Load()
        {
            if (File.Exists(file))
            {
                string json = File.ReadAllText(file);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
            }
        }
    }
}