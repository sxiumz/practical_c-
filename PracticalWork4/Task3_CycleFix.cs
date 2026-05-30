using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PracticalWork4
{
    class Author
    {
        public string Name { get; set; }
        public List<Book> Books { get; set; }
    }

    class Book
    {
        public string Title { get; set; }

        [JsonIgnore] // фікс
        public Author Author { get; set; }
    }

    class Task3_CycleFix
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Cycle Fix ===");

            var author = new Author
            {
                Name = "Test",
                Books = new List<Book>()
            };

            author.Books.Add(new Book { Title = "Book1", Author = author });

            string json = JsonSerializer.Serialize(author, new JsonSerializerOptions { WriteIndented = true });

            Console.WriteLine(json);
        }
    }
}