using System;
using System.Text;
using Tumakov11.BankAccounts;
using Tumakov11.Buildings;

namespace Tumakov11
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторная работа 11");
            Console.WriteLine(new string('=', 60));

            DemonstrateBankAccounts();
            Console.WriteLine();
            DemonstrateBuildings();
        }

        private static void DemonstrateBankAccounts()
        {
            Console.WriteLine("Упражнение 11.1. Фабрика банковских счетов");
            Console.WriteLine("Упражнение 11.2. Классы банковского счёта вынесены в отдельную сборку Tumakov11.BankAccounts.dll.");
            Console.WriteLine("Создание счетов через фабрику, хранение в хеш-таблице, закрытие счёта.");

            FactoryBankAccount factory = new FactoryBankAccount();

            string firstNumber = factory.CreateAccount("Иван Иванов");
            string secondNumber = factory.CreateAccount("Марина Петрова", 1000m);
            string thirdNumber = factory.CreateAccount("Сергей Смирнов", 500m, BankAccountType.Credit);

            Console.WriteLine("Создан счёт №" + firstNumber + ": " + factory.GetAccount(firstNumber));
            Console.WriteLine("Создан счёт №" + secondNumber + ": " + factory.GetAccount(secondNumber));
            Console.WriteLine("Создан счёт №" + thirdNumber + ": " + factory.GetAccount(thirdNumber));

            BankAccount secondAccount = factory.GetAccount(secondNumber);
            if (secondAccount != null)
            {
                secondAccount.Deposit(250m);
                bool withdrawn = secondAccount.Withdraw(100m);
                Console.WriteLine("После операций: " + secondAccount + "; снятие 100 = " + withdrawn);
            }

            bool closed = factory.CloseAccount(thirdNumber);
            if (closed)
            {
                Console.WriteLine("Счёт №" + thirdNumber + " закрыт и удалён из хеш-таблицы.");
            }
            else
            {
                Console.WriteLine("Не удалось закрыть счёт №" + thirdNumber + ".");
            }

            Console.WriteLine("Счетов в фабрике после закрытия: " + factory.Count);
            Console.WriteLine("Счёт №" + thirdNumber + " всё ещё в фабрике: " + factory.ContainsAccount(thirdNumber));
        }

        private static void DemonstrateBuildings()
        {
            Console.WriteLine("Домашнее задание 11.1. Фабрика зданий Creator");
            Console.WriteLine("Домашнее задание 11.2. Классы здания и Creator вынесены в отдельную сборку Tumakov11.Buildings.dll.");
            Console.WriteLine("Создание зданий через Creator, хранение в хеш-таблице, удаление здания.");

            Building first = Creator.CreateBuild(25.5, 9, 180, 4);
            Building second = Creator.CreateBuild(12.0, 5, 60, 2);
            Building third = Creator.CreateBuild();

            Console.WriteLine("Создано здание: " + first);
            Console.WriteLine("Создано здание: " + second);
            Console.WriteLine("Создано здание по умолчанию: " + third);

            Building found = Creator.GetBuild(second.UniqueNumber);
            if (found == null)
            {
                Console.WriteLine("Поиск здания " + second.UniqueNumber + ": не найдено");
            }
            else
            {
                Console.WriteLine("Поиск здания " + second.UniqueNumber + ": " + found.ToString());
            }

            bool removed = Creator.RemoveBuild(second.UniqueNumber);
            if (removed)
            {
                Console.WriteLine("Здание " + second.UniqueNumber + " удалено из хеш-таблицы.");
            }
            else
            {
                Console.WriteLine("Не удалось удалить здание " + second.UniqueNumber + ".");
            }

            Console.WriteLine("Зданий в Creator после удаления: " + Creator.Count);
            Console.WriteLine("Здание " + second.UniqueNumber + " всё ещё в Creator: " + (Creator.GetBuild(second.UniqueNumber) != null));
        }
    }
}
