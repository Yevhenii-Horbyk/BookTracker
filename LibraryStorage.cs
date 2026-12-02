using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace BookTracker
{
    public class LibraryStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public LibraryStorage(string filePath = "books_data.json")
        {
            _filePath = filePath;
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public void Save(List<Book> books)
        {
            try
            {
                string json = JsonSerializer.Serialize(books, _options);
                File.WriteAllText(_filePath, json);
                Console.WriteLine($"[OK] Дані збережено у файл '{_filePath}' ({books.Count} записів).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка збереження]: {ex.Message}");
            }
        }

        public List<Book> Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine($"[Інфо] Файл '{_filePath}' не знайдено. Повернуто порожній список.");
                    return new List<Book>();
                }

                string json = File.ReadAllText(_filePath);
                var books = JsonSerializer.Deserialize<List<Book>>(json, _options);
                Console.WriteLine($"[OK] Завантажено {books?.Count ?? 0} записів із файлу '{_filePath}'.");
                return books ?? new List<Book>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка читання]: {ex.Message}");
                return new List<Book>();
            }
        }
    }
}
