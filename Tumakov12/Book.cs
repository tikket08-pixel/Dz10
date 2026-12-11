namespace Tumakov12.Books;

/// <summary>
/// Делегат для сравнения двух книг по выбранному критерию.
/// </summary>
public delegate int BookComparison(Book first, Book second);

/// <summary>
/// Книга для домашнего задания 12.2.
/// </summary>
public sealed class Book
{
    public string Title { get; }
    public string Author { get; }
    public string Publisher { get; }

    public Book(string title, string author, string publisher)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название книги не может быть пустым.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Автор книги не может быть пустым.", nameof(author));
        }

        if (string.IsNullOrWhiteSpace(publisher))
        {
            throw new ArgumentException("Издательство книги не может быть пустым.", nameof(publisher));
        }

        Title = title.Trim();
        Author = author.Trim();
        Publisher = publisher.Trim();
    }

    public override string ToString()
    {
        return $"«{Title}» — {Author}, издательство «{Publisher}»";
    }
}
