using Tumakov.Classes; 
using Tumakov_Lab12.Classes;

namespace Tumakov_Lab12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Упр 12.1 Сравнение счетов ---");
            BankFactory factory = new BankFactory();
            int acc1 = factory.CreateAccount(100);
            int acc2 = factory.CreateAccount(100);

            BankAccount b1 = factory.GetAccount(acc1);
            BankAccount b2 = factory.GetAccount(acc2);

            Console.WriteLine("b1 == b2: " + (b1 == b2)); // Должно быть false, номера разные
            Console.WriteLine("b1 != b2: " + (b1 != b2));

            Console.WriteLine("\n--- Упр 12.2 Рациональные числа ---");
            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(1, 4);
            Console.WriteLine("r1: " + r1);
            Console.WriteLine("r2: " + r2);
            Console.WriteLine("r1 + r2 = " + (r1 + r2));
            Console.WriteLine("r1 > r2 = " + (r1 > r2));

            Console.WriteLine("\n--- ДЗ 12.1 Комплексные числа ---");
            ComplexNumber c1 = new ComplexNumber(1, 2);
            ComplexNumber c2 = new ComplexNumber(3, 4);
            Console.WriteLine("c1 + c2 = " + (c1 + c2));
            Console.WriteLine("c1 * c2 = " + (c1 * c2));

            Console.WriteLine("\n--- ДЗ 12.2 Сортировка книг ---");
            Book[] myBooks = new Book[]
            {
                new Book("Война и мир", "Толстой", "АСТ"),
                new Book("Муму", "Тургенев", "Эксмо"),
                new Book("Азбука", "Народ", "Просвет")
            };
            BookContainer container = new BookContainer(myBooks);

            Console.WriteLine("До сортировки:");
            container.PrintBooks();

            // Сортировка по названию с использованием анонимного метода
            container.SortBooks(delegate (Book a, Book b)
            {
                return string.Compare(a.Title, b.Title);
            });

            Console.WriteLine("\nПосле сортировки по названию:");
            container.PrintBooks();
        }
    }
}
