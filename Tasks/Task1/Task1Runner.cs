using System.Globalization;

namespace Tasks.Students;

/// <summary>
/// Сценарий выполнения задачи 1.
/// </summary>
public static class Task1Runner
{
    public static void Run()
    {
        Console.WriteLine("Задача 1. Студенты и мероприятия");
        Console.WriteLine("Описание: программа читает студентов и их группы из текстового файла, " +
                          "проводит розыгрыш мероприятия и записывает мероприятие и участников в файл.");
        Console.WriteLine("Действия пользователя: введите название мероприятия, дату в формате дд.ММ.гггг " +
                          "и количество участников от каждой группы.");

        try
        {
            var students = StudentsFile.Load(DataPaths.StudentsFile);
            var groups = students
                .GroupBy(student => student.Group)
                .OrderBy(group => group.Key, StringComparer.CurrentCulture)
                .ToList();

            Console.WriteLine($"Прочитано студентов: {students.Count}, групп: {groups.Count}.");

            foreach (var group in groups)
            {
                Console.WriteLine($"  {group.Key}: {string.Join(", ", group.Select(student => student.FullName))}");
            }

            if (groups.Count < 2)
            {
                throw new InvalidOperationException("Для проведения розыгрыша необходимо как минимум две группы.");
            }

            var history = new EventHistoryFile(DataPaths.EventsFile);
            IReadOnlyList<ScheduledEvent> recentEvents = history.LoadLast(3);

            if (recentEvents.Count > 0)
            {
                Console.WriteLine("При розыгрыше учтены последние мероприятия:");
                foreach (ScheduledEvent recentEvent in recentEvents)
                {
                    Console.WriteLine($"  {recentEvent.Date:dd.MM.yyyy} — {recentEvent.Name} ({recentEvent.Participants.Count} чел.)");
                }
            }
            else
            {
                Console.WriteLine("История мероприятий пуста — вероятность у всех студентов одинаковая.");
            }

            string eventName = ReadNonEmpty("Введите название мероприятия: ");
            DateTime eventDate = ReadDate("Введите дату мероприятия (дд.ММ.гггг): ");
            int perGroup = ReadPositiveInt("Сколько человек выбрать от каждой группы? ");

            var selected = EventDraw.DrawParticipants(students, perGroup, recentEvents, Random.Shared);

            history.CreateEvent(eventDate, eventName);
            history.AppendParticipants(selected);

            Console.WriteLine("Результаты розыгрыша:");
            foreach (Student student in selected)
            {
                Console.WriteLine($"  {student.FullName} ({student.Group})");
            }

            Console.WriteLine($"Мероприятие и список участников записаны в файл: {history.FilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (value is null)
            {
                throw new InvalidOperationException("Ввод был завершён до получения данных.");
            }

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Строка не может быть пустой. Попробуйте ещё раз.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (value is null)
            {
                throw new InvalidOperationException("Ввод был завершён до получения данных.");
            }

            if (DateTime.TryParseExact(
                    value.Trim(),
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Неверный формат даты. Пример: 30.11.2022.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (value is null)
            {
                throw new InvalidOperationException("Ввод был завершён до получения данных.");
            }

            if (int.TryParse(value, out int number) && number > 0)
            {
                return number;
            }

            Console.WriteLine("Введите целое число больше нуля.");
        }
    }
}
