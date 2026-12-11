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

        //Добавление книги в библиотеку
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        //Получение списка всех книг
        public IEnumerable<Book> GetAllBooks()
        {
            return books.AsReadOnly();
        }

        //Метод сортировки книг
        public void Sort(ComparisonDelegate<Book> comparison)
        {
            books.Sort(comparison.Invoke);//для явного вызова делегата 
        }
        public static int CompareByTitle(Book book1, Book book2)
        {
            return String.Compare(book1.Title, book2.Title, StringComparison.OrdinalIgnoreCase);//сравнение строк без учета регистра символов
        }
        //Сортировка по имени автора
        public static int CompareByAuthor(Book book1, Book book2)
        {
            return String.Compare(book1.Author, book2.Author, StringComparison.OrdinalIgnoreCase);
        }

        //Сортировка по издательству
        public static int CompareByPublisher(Book book1, Book book2)
        {
            return String.Compare(book1.Publisher, book2.Publisher, StringComparison.OrdinalIgnoreCase);
        }
    }

}
