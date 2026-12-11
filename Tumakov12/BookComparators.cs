namespace Tumakov12.Books;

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
