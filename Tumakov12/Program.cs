using System;
using System.Text;
using Tumakov12.BankAccounts;
using Tumakov12.Books;
using Tumakov12.ComplexNumbers;
using Tumakov12.Rationals;

namespace Tumakov12
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторная работа 12");
            Console.WriteLine(new string('=', 60));

            DemonstrateBankAccountOperators();
            Console.WriteLine();
            DemonstrateRational();
            Console.WriteLine();
            DemonstrateComplexNumbers();
            Console.WriteLine();
            DemonstrateBookSorting();
        }

        private static void DemonstrateBankAccountOperators()
        {
            Console.WriteLine("Упражнение 12.1. Банковский счёт: ==, !=, Equals, GetHashCode, ToString");

            BankAccount first = new BankAccount("ACC-001", "Игорь Петров", 1000m);
            BankAccount second = new BankAccount("ACC-001", "Игорь Петров", 1000m);
            BankAccount third = new BankAccount("ACC-002", "Ольга Смирнова", 500m);

            Console.WriteLine($"first:  {first}");
            Console.WriteLine($"second: {second}");
            Console.WriteLine($"third:  {third}");

            Console.WriteLine($"first == second: {first == second}");
            Console.WriteLine($"first != second: {first != second}");
            Console.WriteLine($"first == third:  {first == third}");
            Console.WriteLine($"first != third:  {first != third}");
            Console.WriteLine($"first.Equals(second): {first.Equals(second)}");
            Console.WriteLine($"first.Equals(third):  {first.Equals(third)}");
            Console.WriteLine($"first.GetHashCode() == second.GetHashCode(): {first.GetHashCode() == second.GetHashCode()}");
            Console.WriteLine($"first.GetHashCode() == third.GetHashCode():  {first.GetHashCode() == third.GetHashCode()}");
        }

        private static void DemonstrateRational()
        {
            Console.WriteLine("Упражнение 12.2. Рациональные числа");

            Rational first = new Rational(1, 2);
            Rational second = new Rational(3, 4);
            Rational third = new Rational(-1, 2);

            Console.WriteLine($"first = {first}, second = {second}, third = {third}");
            Console.WriteLine($"{first} + {second} = {first + second}");
            Console.WriteLine($"{first} - {second} = {first - second}");
            Console.WriteLine($"{first} * {second} = {first * second}");
            Console.WriteLine($"{first} / {second} = {first / second}");
            Console.WriteLine($"{first} % {second} = {first % second}");
            Console.WriteLine($"{new Rational(3, 4)} % {new Rational(1, 2)} = {new Rational(3, 4) % new Rational(1, 2)}");
            Console.WriteLine($"{new Rational(1, 2)} % {new Rational(1, 3)} = {new Rational(1, 2) % new Rational(1, 3)}");

            Console.WriteLine($"first == new Rational(2, 4): {first == new Rational(2, 4)}");
            Console.WriteLine($"first != second: {first != second}");
            Console.WriteLine($"first < second: {first < second}");
            Console.WriteLine($"first > second: {first > second}");
            Console.WriteLine($"first <= second: {first <= second}");
            Console.WriteLine($"first >= second: {first >= second}");
            Console.WriteLine($"++first = {++first}, --first = {--first}");

            int integerPart = (int)first;
            float realPart = (float)first;
            Rational fromInt = 5;
            Rational fromFloat = (Rational)2.5f;
            Console.WriteLine($"(int){first} = {integerPart}");
            Console.WriteLine($"(float){first} = {realPart}");
            Console.WriteLine($"int 5 -> Rational: {fromInt}");
            Console.WriteLine($"float 2.5 -> Rational: {fromFloat}");
            Console.WriteLine($"GetHashCode first и new Rational(2, 4): {first.GetHashCode() == new Rational(2, 4).GetHashCode()}");
        }

        private static void DemonstrateComplexNumbers()
        {
            Console.WriteLine("Домашнее задание 12.1. Комплексные числа");

            ComplexNumber first = new ComplexNumber(3, 4);
            ComplexNumber second = new ComplexNumber(-1, 2);
            ComplexNumber equalToFirst = new ComplexNumber(3, 4);

            Console.WriteLine($"first = {first}");
            Console.WriteLine($"second = {second}");
            Console.WriteLine($"Сумма: {first + second}");
            Console.WriteLine($"Разность: {first - second}");
            Console.WriteLine($"Произведение: {first * second}");
            Console.WriteLine($"first == equalToFirst: {first == equalToFirst}");
            Console.WriteLine($"first != second: {first != second}");
            Console.WriteLine($"first.Equals(equalToFirst): {first.Equals(equalToFirst)}");
            Console.WriteLine($"first.GetHashCode() == equalToFirst.GetHashCode(): {first.GetHashCode() == equalToFirst.GetHashCode()}");
        }

        private static void DemonstrateBookSorting()
        {
            Console.WriteLine("Домашнее задание 12.2. Сортировка книг с помощью делегата");

            Library library = new Library(new Book[]
            {
                new Book("Война и мир", "Лев Толстой", "Альфа"),
                new Book("Преступление и наказание", "Федор Достоевский", "Омега"),
                new Book("Отцы и дети", "Иван Тургенев", "Зета")
            });

            PrintBooks("Исходный порядок книг:", library);

            BookComparison byTitle = BookComparators.ByTitle;
            library.Sort(byTitle);
            PrintBooks("Сортировка по названию:", library);

            BookComparison byAuthor = BookComparators.ByAuthor;
            library.Sort(byAuthor);
            PrintBooks("Сортировка по автору:", library);

            BookComparison byPublisher = BookComparators.ByPublisher;
            library.Sort(byPublisher);
            PrintBooks("Сортировка по издательству:", library);
        }

        private static void PrintBooks(string header, Library library)
        {
            Console.WriteLine(header);

            foreach (Book book in library.Books)
            {
                Console.WriteLine($"  {book}");
            }
        }
    }
}
