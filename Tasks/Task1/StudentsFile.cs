namespace Tasks.Students;

/// <summary>
/// Чтение списка студентов из текстового файла.
/// Формат строки: Группа;ФИО студента.
/// Пустые строки и строки, начинающиеся с #, пропускаются.
/// </summary>
public static class StudentsFile
{
    public static List<Student> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл со студентами не найден: {filePath}", filePath);
        }

        var students = new List<Student>();

        foreach (string rawLine in File.ReadAllLines(filePath))
        {
            string line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            int separatorIndex = line.IndexOf(';');
            if (separatorIndex < 0)
            {
                throw new FormatException($"Неверный формат строки в файле студентов: «{rawLine}». Ожидается «Группа;ФИО».");
            }

            string group = line[..separatorIndex].Trim();
            string fullName = line[(separatorIndex + 1)..].Trim();

            if (group.Length == 0 || fullName.Length == 0)
            {
                throw new FormatException($"Пустая группа или ФИО в строке: «{rawLine}».");
            }

            students.Add(new Student(fullName, group));
        }

        if (students.Count == 0)
        {
            throw new InvalidOperationException("В файле студентов не найдено ни одной записи.");
        }

        return students;
    }
}
