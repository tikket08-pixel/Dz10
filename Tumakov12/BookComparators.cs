namespace Tumakov12.Books
{
    public static class BookComparators
    {
        public static int ByTitle(Book first, Book second)
        {
            return string.Compare(first.Title, second.Title, true);
        }

        public static int ByAuthor(Book first, Book second)
        {
            return string.Compare(first.Author, second.Author, true);
        }

        public static int ByPublisher(Book first, Book second)
        {
            return string.Compare(first.Publisher, second.Publisher, true);
        }
    }
}
