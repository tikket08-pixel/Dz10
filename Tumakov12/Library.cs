using System;

namespace Tumakov12.Books
{
    public class Library
    {
        private Book[] _books;

        public Library(Book[] books)
        {
            if (books == null)
            {
                throw new ArgumentNullException("books");
            }

            _books = books;
        }

        public Book[] Books
        {
            get { return _books; }
        }

        public void Sort(BookComparison comparison)
        {
            if (comparison == null)
            {
                throw new ArgumentNullException("comparison");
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
}
