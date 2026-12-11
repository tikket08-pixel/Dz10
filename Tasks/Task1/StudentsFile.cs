using System;
using System.Collections.Generic;
using System.IO;

namespace Tasks.Students
{
    public static class StudentsFile
    {
        public static List<Student> Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл со студентами не найден: " + filePath, filePath);
            }

            List<Student> students = new List<Student>();
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                int separatorIndex = line.IndexOf(';');
                if (separatorIndex < 0)
                {
                    throw new FormatException("Неверный формат строки в файле студентов: «" + lines[i] + "». Ожидается «Группа;ФИО».");
                }

                string group = line.Substring(0, separatorIndex).Trim();
                string fullName = line.Substring(separatorIndex + 1).Trim();

                if (group.Length == 0 || fullName.Length == 0)
                {
                    throw new FormatException("Пустая группа или ФИО в строке: «" + lines[i] + "».");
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
}
