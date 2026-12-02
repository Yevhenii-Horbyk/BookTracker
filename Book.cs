using System;

namespace BookTracker
{
    public enum BookGenre
    {
        Fiction,
        Science,
        Psychology,
        Philosophy,
        Programming
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public BookGenre Genre { get; set; }
        public int Pages { get; set; }
        public double Rating { get; set; }
        public DateTime FinishedDate { get; set; }

        public Book(int id, string title, string author, BookGenre genre, int pages, double rating, DateTime finishedDate)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            Pages = pages;
            Rating = rating;
            FinishedDate = finishedDate;
        }

        public override string ToString()
        {
            return $"[{Id}] \"{Title}\" — {Author} | Жанр: {Genre} | Стор.: {Pages} | Оцінка: {Rating:F1}/10 | Дата: {FinishedDate:yyyy-MM-dd}";
        }
    }
}
