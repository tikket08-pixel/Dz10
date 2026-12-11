using System;

namespace Tumakov12.Books
{
    public delegate int BookComparison(Book first, Book second);

    public class Book
    {
        public string Title;
        public string Author;
        public string Publisher;

        public Book(string title, string author, string publisher)
        {
            if (title == null || title.Trim().Length == 0)
            {
                throw new ArgumentException("Название книги не может быть пустым.", "title");
            }

            if (author == null || author.Trim().Length == 0)
            {
                throw new ArgumentException("Автор книги не может быть пустым.", "author");
            }

            if (publisher == null || publisher.Trim().Length == 0)
            {
                throw new ArgumentException("Издательство книги не может быть пустым.", "publisher");
            }

            Title = title.Trim();
            Author = author.Trim();
            Publisher = publisher.Trim();
        }

        public override string ToString()
        {
            return "«" + Title + "» — " + Author + ", издательство «" + Publisher + "»";
        }
    }
}
