namespace Tumakov12.Books;

/// <summary>
/// Готовые методы сравнения книг по одному полю.
/// В тестовом примере из них создаются экземпляры делегата <see cref="BookComparison"/>.
/// </summary>
public static class BookComparators
{
    public static int ByTitle(Book first, Book second)
    {
        return string.Compare(first.Title, second.Title, StringComparison.CurrentCultureIgnoreCase);
    }

    public static int ByAuthor(Book first, Book second)
    {
        return string.Compare(first.Author, second.Author, StringComparison.CurrentCultureIgnoreCase);
    }

    public static int ByPublisher(Book first, Book second)
    {
        return string.Compare(first.Publisher, second.Publisher, StringComparison.CurrentCultureIgnoreCase);
    }
}
