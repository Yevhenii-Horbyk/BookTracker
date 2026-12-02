using System;
using System.Collections.Generic;
using System.Linq;

namespace BookTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Book> library = new List<Book>
            {
                new Book(1, "Чистий код", "Роберт Мартін", BookGenre.Programming, 464, 9.2, new DateTime(2026, 9, 12)),
                new Book(2, "Держава", "Платон", BookGenre.Philosophy, 352, 8.8, new DateTime(2026, 9, 28)),
                new Book(3, "Людина в пошуках справжнього сенсу", "Віктор Франкл", BookGenre.Psychology, 200, 9.6, new DateTime(2026, 10, 14)),
                new Book(4, "Коротка історія часу", "Стівен Гокінг", BookGenre.Science, 256, 8.9, new DateTime(2026, 11, 2)),
                new Book(5, "Соляріс", "Станіслав Лем", BookGenre.Fiction, 288, 9.0, new DateTime(2026, 11, 19)),
                new Book(6, "Мистецтво любити", "Еріх Фромм", BookGenre.Psychology, 192, 9.1, new DateTime(2026, 11, 29))
            };

            Console.WriteLine("=== Усі прочитані книги ===");
            foreach (var book in library)
            {
                Console.WriteLine(book);
            }

            Dictionary<BookGenre, int> pagesByGenre = new Dictionary<BookGenre, int>();
            foreach (var book in library)
            {
                if (!pagesByGenre.ContainsKey(book.Genre))
                    pagesByGenre[book.Genre] = 0;

                pagesByGenre[book.Genre] += book.Pages;
            }

            Console.WriteLine("\n=== Статистика сторінок за жанрами (Dictionary) ===");
            foreach (var entry in pagesByGenre)
            {
                Console.WriteLine($"Жанр {entry.Key}: {entry.Value} стор.");
            }

            var topRated = library
                .OrderByDescending(b => b.Rating)
                .ThenBy(b => b.Pages)
                .ToList();

            Console.WriteLine("\n=== Рейтинг книг (від найвищої оцінки) ===");
            foreach (var book in topRated)
            {
                Console.WriteLine($"{book.Rating:F1}/10 — \"{book.Title}\" ({book.Author})");
            }

            int totalPages = library.Sum(b => b.Pages);
            double avgRating = library.Average(b => b.Rating);
            Console.WriteLine($"\nЗагалом прочитано: {library.Count} книг ({totalPages} стор.). Середня оцінка: {avgRating:F2}/10.");

            Console.WriteLine("\n=== Робота з файловою системою та JSON ===");
            LibraryStorage storage = new LibraryStorage("books_data.json");
            storage.Save(library);

            List<Book> loadedBooks = storage.Load();
            Console.WriteLine($"Перевірка цілісності: перша завантажена книга — \"{loadedBooks.FirstOrDefault()?.Title}\".");
        }
    }
}
