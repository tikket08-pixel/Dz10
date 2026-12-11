using System;
using System.Collections.Generic;
using System.Globalization;

namespace Tasks.Students
{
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
                List<Student> students = StudentsFile.Load(DataPaths.StudentsFile);

                List<string> groupNames = new List<string>();

                for (int i = 0; i < students.Count; i++)
                {
                    if (!groupNames.Contains(students[i].Group))
                    {
                        groupNames.Add(students[i].Group);
                    }
                }

                groupNames.Sort();

                Console.WriteLine("Прочитано студентов: " + students.Count + ", групп: " + groupNames.Count + ".");

                for (int g = 0; g < groupNames.Count; g++)
                {
                    string groupName = groupNames[g];
                    List<string> names = new List<string>();

                    for (int i = 0; i < students.Count; i++)
                    {
                        if (students[i].Group == groupName)
                        {
                            names.Add(students[i].FullName);
                        }
                    }

                    Console.WriteLine("  " + groupName + ": " + string.Join(", ", names.ToArray()));
                }

                if (groupNames.Count < 2)
                {
                    throw new InvalidOperationException("Для проведения розыгрыша необходимо как минимум две группы.");
                }

                EventHistoryFile history = new EventHistoryFile(DataPaths.EventsFile);
                List<ScheduledEvent> recentEvents = history.LoadLast(3);

                if (recentEvents.Count > 0)
                {
                    Console.WriteLine("При розыгрыше учтены последние мероприятия:");

                    for (int i = 0; i < recentEvents.Count; i++)
                    {
                        Console.WriteLine("  " + recentEvents[i].Date.ToString("dd.MM.yyyy") + " — " + recentEvents[i].Name +
                                          " (" + recentEvents[i].Participants.Count + " чел.)");
                    }
                }
                else
                {
                    Console.WriteLine("История мероприятий пуста — вероятность у всех студентов одинаковая.");
                }

                string eventName = ReadNonEmpty("Введите название мероприятия: ");
                DateTime eventDate = ReadDate("Введите дату мероприятия (дд.ММ.гггг): ");
                int perGroup = ReadPositiveInt("Сколько человек выбрать от каждой группы? ");

                Random random = new Random();
                List<Student> selected = EventDraw.DrawParticipants(students, perGroup, recentEvents, random);

                history.CreateEvent(eventDate, eventName);
                history.AppendParticipants(selected);

                Console.WriteLine("Результаты розыгрыша:");

                for (int i = 0; i < selected.Count; i++)
                {
                    Console.WriteLine("  " + selected[i].FullName + " (" + selected[i].Group + ")");
                }

                Console.WriteLine("Мероприятие и список участников записаны в файл: " + history.FilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Console.ReadLine();

                if (value == null)
                {
                    throw new InvalidOperationException("Ввод был завершён до получения данных.");
                }

                if (value.Trim().Length > 0)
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
                string value = Console.ReadLine();

                if (value == null)
                {
                    throw new InvalidOperationException("Ввод был завершён до получения данных.");
                }

                DateTime date;

                if (DateTime.TryParseExact(value.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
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
                string value = Console.ReadLine();

                if (value == null)
                {
                    throw new InvalidOperationException("Ввод был завершён до получения данных.");
                }

                int number;

                if (int.TryParse(value, out number) && number > 0)
                {
                    return number;
                }

                Console.WriteLine("Введите целое число больше нуля.");
            }
        }
    }
}
