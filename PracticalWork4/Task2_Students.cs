using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PracticalWork4
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double AverageScore { get; set; }
    }

    class Task2_Students
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Students ===");

            var students = new List<Student>
            {
                new Student { Name="Іван", Age=20, AverageScore=90 },
                new Student { Name="Олег", Age=21, AverageScore=85 },
                new Student { Name="Анна", Age=19, AverageScore=95 },
                new Student { Name="Марія", Age=22, AverageScore=88 },
                new Student { Name="Денис", Age=20, AverageScore=80 }
            };

            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("students.json", json);

            var loaded = JsonSerializer.Deserialize<List<Student>>(File.ReadAllText("students.json"));

            foreach (var s in loaded)
                Console.WriteLine($"{s.Name} {s.Age} {s.AverageScore}");
        }
    }
}