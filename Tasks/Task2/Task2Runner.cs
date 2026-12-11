namespace Tasks.Hobbies;

/// <summary>
/// Сценарий выполнения задачи 2.
/// </summary>
public static class Task2Runner
{
    public static void Run()
    {
        Console.WriteLine("Задача 2. Хобби и события");
        Console.WriteLine("Описание: у каждого человека есть хобби; программа выводит реакцию тех, " +
                          "чьё увлечение совпало с введённым событием.");
        Console.WriteLine("Действия пользователя: выберите событие из списка (номером) или введите его название.");

        Person[] people =
        {
            new("Анна", "сериалы", "«Обязательно посмотрю новые серии в выходные!»", "сериал"),
            new("Борис", "футбол", "«Пойду на стадион болеть за любимую команду!»", "футбол", "матч"),
            new("Виктор", "программирование", "«Уже открываю IDE и регистрируюсь!»", "программирован", "хакатон", "код"),
            new("Мария", "концерты", "«Беру билет в первый ряд!»", "концерт", "музык")
        };

        var tracker = new HobbyEventTracker(people);

        Console.WriteLine("Люди и их увлечения:");
        tracker.PrintPeople();

        string[] availableEvents =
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
            Console.WriteLine($"  {i + 1}. {availableEvents[i]}");
        }

        Console.Write("Введите номер события из списка или название события: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Событие не введено.");
            return;
        }

        string eventName;

        if (int.TryParse(input.Trim(), out int number) && number >= 1 && number <= availableEvents.Length)
        {
            eventName = availableEvents[number - 1];
        }
        else
        {
            eventName = input.Trim();
        }

        Console.WriteLine($"Выбрано событие: «{eventName}»");
        tracker.PrintReactions(eventName);
    }
}
