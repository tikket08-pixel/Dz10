using System;

namespace Tasks.Hobbies
{
    public static class Task2Runner
    {
        public static void Run()
        {
            Console.WriteLine("Задача 2. Хобби и события");
            Console.WriteLine("Описание: у каждого человека есть хобби; программа выводит реакцию тех, " +
                              "чьё увлечение совпало с введённым событием.");
            Console.WriteLine("Действия пользователя: выберите событие из списка (номером) или введите его название.");

            Person[] people = new Person[]
            {
                new Person("Анна", "сериалы", "«Обязательно посмотрю новые серии в выходные!»", "сериал"),
                new Person("Борис", "футбол", "«Пойду на стадион болеть за любимую команду!»", "футбол"),
                new Person("Виктор", "программирование", "«Уже открываю IDE и регистрируюсь!»", "программирован"),
                new Person("Мария", "концерты", "«Беру билет в первый ряд!»", "концерт")
            };

            HobbyEventTracker tracker = new HobbyEventTracker(people);

            Console.WriteLine("Люди и их увлечения:");
            tracker.PrintPeople();

            string[] availableEvents = new string[]
            {
                "Выход нового сезона сериала",
                "Финал чемпионата мира по футболу",
                "Концерт симфонического оркестра",
                "Хакатон по программированию",
                "Выставка современного искусства"
            };

            Console.WriteLine("Заранее определённый список событий:");

            for (int i = 0; i < availableEvents.Length; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + availableEvents[i]);
            }

            Console.Write("Введите номер события из списка или название события: ");
            string input = Console.ReadLine();

            if (input == null || input.Trim().Length == 0)
            {
                Console.WriteLine("Событие не введено.");
                return;
            }

            string eventName;
            int number;

            if (int.TryParse(input.Trim(), out number) && number >= 1 && number <= availableEvents.Length)
            {
                eventName = availableEvents[number - 1];
            }
            else
            {
                eventName = input.Trim();
            }

            Console.WriteLine("Выбрано событие: «" + eventName + "»");
            tracker.PrintReactions(eventName);
        }
    }
}
