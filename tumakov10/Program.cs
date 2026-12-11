using System;
using tumakov10.BankAccount7._1;
using tumakov10.Book;
using tumakov10.FactoryBankAccounts;
using tumakov10.Number;
using tumakov10.Rational;

namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 11.1");

            var bankFactory = new FactoryBankAccount();

            try
            {
                //счет без начального баланса
                bankFactory.CreateAccount("ACC001", "Иван Иванов");
                Console.WriteLine($"Создан счёт ACC001 для Ивана Иванова");

                //баланс нового счета
                decimal balance = bankFactory.GetBalance("ACC001");
                Console.WriteLine($"Баланс счёта ACC001: {balance}");

                //счет с начальным балансом
                bankFactory.CreateAccount("ACC002", "Марина Петрова", 1000m);
                Console.WriteLine($"Создан счёт ACC002 с начальным балансом 1000 рублей");

                //баланс второго счета
                balance = bankFactory.GetBalance("ACC002");
                Console.WriteLine($"Баланс счёта ACC002: {balance}");

                //Закрытие счета
                bool isClosed = bankFactory.CloseAccount("ACC001");
                if (isClosed)
                    Console.WriteLine("Счёт ACC001 успешно закрыт");
                else
                    Console.WriteLine("Ошибка при закрытии счёта ACC001");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Домашнее задание 11.1");
            MyBankAccount firstAccount = Creator.CreateAccount(1000, "Иван Иванов");
            firstAccount.ShowAccountDetails();

            //Пополнение 1 счёта
            firstAccount.Deposit(500);
            firstAccount.ShowAccountDetails();

            //Создаём 2 счёт
            MyBankAccount secondAccount = Creator.CreateAccount(2000, "Елена Петрова");
            secondAccount.ShowAccountDetails();

            //Осуществляем перевод между двумя счетами
            firstAccount.Transfer(secondAccount, 800);
            firstAccount.ShowAccountDetails();
            secondAccount.ShowAccountDetails();

            //Удаляем второй счёт
            bool removed = Creator.RemoveAccount(secondAccount.AccountNumber);
            if (removed)
            {
                Console.WriteLine("Второй счёт удалён");
            }
            else
            {
                Console.WriteLine("Ошибка удаления счёта");
            }
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Упражнение 12.1 ");
            MyBankAccount account1 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account2 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account3 = new MyBankAccount(500m, "Сергей Сидоров");

            Console.WriteLine("account1: " + account1.ToString());
            Console.WriteLine("account2: " + account2.ToString());
            Console.WriteLine("account3: " + account3.ToString());

            //Используем новые возможности сравнения
            Console.WriteLine("\nСравниваем объекты:");
            Console.WriteLine("account1 == account2: " + (account1 == account2));
            Console.WriteLine("account1 != account3: " + (account1 != account3));
            Console.WriteLine("account1.Equals(account2): " + account1.Equals(account2));
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Упражнение 12.2 ");
            Rational frac1 = new Rational(1, 2);
            Rational frac2 = new Rational(3, 4);
            Rational frac3 = new Rational(-1, 2);

            Console.WriteLine($"frac1: {frac1}");
            Console.WriteLine($"frac2: {frac2}");
            Console.WriteLine($"frac3: {frac3}");

            Console.WriteLine($"Сложение: {frac1} + {frac2} = {(frac1 + frac2)}");
            Console.WriteLine($"Вычитание: {frac1} - {frac2} = {(frac1 - frac2)}");
            Console.WriteLine($"Умножение: {frac1} * {frac2} = {(frac1 * frac2)}");
            Console.WriteLine($"Деление: {frac1} / {frac2} = {(frac1 / frac2)}");
            Console.WriteLine($"Остаток: {frac1} % {frac2} = {(frac1 % frac2)}");

            int integerPart = (int)frac1;
            double realPart = (double)frac1;
            Console.WriteLine($"Преобразование в целые числа:Frac1 ({frac1}) → Целое число: {integerPart}Frac1 ({frac1}) → Вещественное число: {realPart}");

            Console.WriteLine($"Фракция после инкремента: {++frac1}");
            Console.WriteLine($"Фракция после декремента: {--frac1}");

            Console.WriteLine($"Сравнения:frac1 == frac2: {frac1 == frac2}");
            Console.WriteLine($"frac1 != frac2: {frac1 != frac2}");
            Console.WriteLine($"frac1 > frac2: {frac1 > frac2}");
            Console.WriteLine($"frac1 < frac2: {frac1 < frac2}");
            Console.WriteLine($"frac1 >= frac2: {frac1 >= frac2}");
            Console.WriteLine($"frac1 <= frac2: {frac1 <= frac2}");
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Домашнее задание 12.1");

            ComplexNumber num1 = new ComplexNumber(3, 4);
            ComplexNumber num2 = new ComplexNumber(-1, 2);

            Console.WriteLine("Сумма:");
            ComplexNumber sum = num1 + num2;
            Console.WriteLine(sum.ToString());

            Console.WriteLine("Разность:");
            ComplexNumber diff = num1 - num2;
            Console.WriteLine(diff.ToString());

            Console.WriteLine("Произведение:");
            ComplexNumber product = num1 * num2;
            Console.WriteLine(product.ToString());

            ComplexNumber equalNum = new ComplexNumber(3, 4);
            Console.WriteLine($"num1 равно equalNum: {num1.Equals(equalNum)}");
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Домашнее задание 12.1");

            var library = new Library(new List<Book>
            {
            new Book("Война и мир", "Лев Толстой", "Альфа"),
            new Book("Преступление и наказание", "Федор Достоевский", "Омега"),
            new Book("Отцы и дети", "Иван Тургенев", "Зета")
            });

            Console.WriteLine("Исходный порядок книг:");
            foreach (var book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }


        }
    }


}

