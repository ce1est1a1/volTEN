namespace Tumakov_Lab12.Classes
{
    public delegate int BookComparator(Book b1, Book b2);

    public class Book
    {
        public string Title;
        public string Author;
        public string Publisher;

        public Book(string t, string a, string p)
        {
            this.Title = t;
            this.Author = a;
            this.Publisher = p;
        }

        public override string ToString()
        {
            return "\"" + Title + "\" (" + Author + ")";
        }
    }

    public class BookContainer
    {
        private Book[] books;

        public BookContainer(Book[] startBooks)
        {
            this.books = startBooks;
        }

        public void SortBooks(BookComparator comparator)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparator(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public void PrintBooks()
        {
            foreach (Book b in books)
            {
                Console.WriteLine(b);
            }
        }
    }
}
