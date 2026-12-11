using DZ_10._2;
using System;
using tumakov10._1;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("#1");
            try
            {
                var manager = new StudentEventsManager();
                var selectedParticipants = manager.SelectParticipants(1);
                string eventName = "Научная конференция";
                DateTime eventDate = DateTime.Now;
                manager.SaveEventToFile(eventName, eventDate, selectedParticipants);

                Console.WriteLine("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine("#2");
            var people = new[] {
            new Person { Name = "Игорь", Hobby = "Футбол" },
            new Person { Name = "Ольга", Hobby = "Рисование" },
            new Person { Name = "Максим", Hobby = "Программирование" }
            };
            var tracker = new EventTracker(people);
            Console.WriteLine("Выберите увлечение:");
            tracker.ShowOptions();
            Console.Write("Ваш  выбор: ");
            string eventChoice = Console.ReadLine();
            tracker.ProcessEvent(eventChoice);
        }
    }
}
