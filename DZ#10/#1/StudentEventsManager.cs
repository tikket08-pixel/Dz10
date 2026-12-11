namespace tumakov10._1
{
    public class StudentEventsManager
    {
        private Dictionary<string, List<string>> _students;

        public StudentEventsManager()
        {
            _students = ReadStudentsFromFile("../../../#1/students.txt"); // читаем список студентов при создании экземпляра класса
        }
        private Dictionary<string, List<string>> ReadStudentsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл '{filePath}' не найден.");

            var studentsDict = new Dictionary<string, List<string>>();
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(';');
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                    continue; // пропускаем некорректные строки

                var group = parts[0].Trim();
                var student = parts[1].Trim();

                if (!studentsDict.ContainsKey(group))
                    studentsDict[group] = new List<string>();

                studentsDict[group].Add(student);
            }
            return studentsDict;
        }
        public List<(string Name, string Group)> SelectParticipants(int numPerGroup)
        {
            Random rnd = new Random();
            var result = new List<(string Name, string Group)>();
            foreach (var group in _students.Keys.OrderBy(g => g)) // перебираем группы
            {
                var currentGroupStudents = _students[group];
                //Перемешиваем список студентов внутри группы
                currentGroupStudents.Shuffle(rnd); // используем расширение метода Shuffle для рандомизации порядка студентов
                //выбираем первых numPerGroup студентов
                result.AddRange(currentGroupStudents.Take(numPerGroup).Select(s => (s, group)));
            }
            return result;
        }
        public void SaveEventToFile(string eventName, DateTime eventDate, List<(string Name, string Group)> participants)
        {
            string filename = "../../../#1/students2.txt";
            using (StreamWriter writer = File.AppendText(filename))
            {
                writer.WriteLine($"{eventDate.ToString("dd.MM.yyyy")}; {eventName}; Участники:");
                foreach ((string name, string group) in participants)
                {
                    writer.WriteLine($"\t{name} ({group})");
                }
            }
        }
    }

    // Расширение метода для перемешивания списков
    static class Extensions
    {
        public static void Shuffle<T>(this IList<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }


    }
}
