namespace Tumakov12.Books;

public sealed class Library
{
    private readonly Book[] _books;

    public Library(Book[] books)
    {
        _books = books ?? throw new ArgumentNullException(nameof(books));
    }

    public IReadOnlyList<Book> Books => _books;

    public void Sort(BookComparison comparison)
    {
        if (comparison is null)
        {
            throw new ArgumentNullException(nameof(comparison));
        }

        for (int i = 1; i < _books.Length; i++)
        {
            Book current = _books[i];
            int j = i - 1;

            while (j >= 0 && comparison(_books[j], current) > 0)
            {
                _books[j + 1] = _books[j];
                j--;
            }

            _books[j + 1] = current;
        }
    }
}
