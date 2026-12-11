namespace tumakov10.Book
{
    public class Library
    {
        public List<Book> books;

        public Library(List<Book> initialBooks)
        {
            if (initialBooks == null)
            {
                throw new ArgumentNullException(nameof(initialBooks));
            }
            else
            {
                books = initialBooks;
            }
        }

        
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        
        public IEnumerable<Book> GetAllBooks()
        {
            return books.AsReadOnly();
        }

       
        public void Sort(ComparisonDelegate<Book> comparison)
        {
            books.Sort(comparison.Invoke);
        }
        public static int CompareByTitle(Book book1, Book book2)
        {
            return String.Compare(book1.Title, book2.Title, StringComparison.OrdinalIgnoreCase);
        }
        
        public static int CompareByAuthor(Book book1, Book book2)
        {
            return String.Compare(book1.Author, book2.Author, StringComparison.OrdinalIgnoreCase);
        }

        public static int CompareByPublisher(Book book1, Book book2)
        {
            return String.Compare(book1.Publisher, book2.Publisher, StringComparison.OrdinalIgnoreCase);
        }
    }

}
