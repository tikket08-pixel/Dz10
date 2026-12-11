namespace DZ_10._2
{
    public class EventTracker
    {
        private readonly Person[] _people;

        public EventTracker(Person[] people)
        {
            if (people == null)
            {
                throw new ArgumentNullException(nameof(people));
            }
            _people = people;
        }
        // Метод для вывода списка возможных увлечений
        public void ShowOptions()
        {
            foreach (var person in _people)
                Console.WriteLine(person);
        }

        // Метод для обработки ввода пользователя и проверки совпадений
        public void ProcessEvent(string eventChoice)
        {
            bool foundMatch = false;
            foreach (var person in _people)
            {
                if (person.Hobby.ToLower().Contains(eventChoice.ToLower()))
                {
                    Console.WriteLine($"Ура! {person.Name} счастлив(а)! Это его (ее) любимое занятие!");
                    foundMatch = true;
                }
            }

            if (!foundMatch)
                Console.WriteLine("Никого не заинтересовало данное событие");
        }
    }
}
