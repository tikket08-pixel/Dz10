using System.Globalization;
using System.Text;

namespace Tasks.Students;

/// <summary>
/// Работа с файлом истории мероприятий.
/// Формат записи:
/// 30.11.2022; Театральная постановка; Участники:
///     Игорь Петров (Группа А)
/// </summary>
public sealed class EventHistoryFile
{
    private readonly string _filePath;

    public EventHistoryFile(string filePath)
    {
        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public IReadOnlyList<ScheduledEvent> LoadAll()
    {
        var events = new List<ScheduledEvent>();

        if (!File.Exists(_filePath))
        {
            return events;
        }

        DateTime? currentDate = null;
        string? currentName = null;
        List<Student>? currentParticipants = null;

        void FlushCurrent()
        {
            if (currentDate.HasValue && currentName is not null && currentParticipants is not null)
            {
                events.Add(new ScheduledEvent(currentDate.Value, currentName, currentParticipants));
            }

            currentDate = null;
            currentName = null;
            currentParticipants = null;
        }

        foreach (string rawLine in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(rawLine))
            {
                FlushCurrent();
                continue;
            }

            if (!char.IsWhiteSpace(rawLine[0]))
            {
                FlushCurrent();

                string[] parts = rawLine.Split(';');
                if (parts.Length < 2)
                {
                    continue;
                }

                if (!DateTime.TryParseExact(
                        parts[0].Trim(),
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    continue;
                }

                currentDate = date;
                currentName = parts[1].Trim();
                currentParticipants = new List<Student>();
            }
            else if (currentParticipants is not null)
            {
                string line = rawLine.Trim();
                int separatorIndex = line.LastIndexOf(" (", StringComparison.Ordinal);

                if (separatorIndex > 0 && line.EndsWith(')'))
                {
                    string name = line[..separatorIndex].Trim();
                    string group = line[(separatorIndex + 2)..^1].Trim();

                    if (name.Length > 0 && group.Length > 0)
                    {
                        currentParticipants.Add(new Student(name, group));
                    }
                }
            }
        }

        FlushCurrent();
        return events;
    }

    /// <summary>
    /// Возвращает последние count мероприятий по дате проведения.
    /// </summary>
    public IReadOnlyList<ScheduledEvent> LoadLast(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<ScheduledEvent>();
        }

        return LoadAll()
            .OrderBy(scheduledEvent => scheduledEvent.Date)
            .TakeLast(count)
            .ToList();
    }

    /// <summary>
    /// Создаёт запись о мероприятии (если файла нет — создаёт файл).
    /// </summary>
    public void CreateEvent(DateTime date, string name)
    {
        EnsureDirectoryExists();

        using var writer = new StreamWriter(_filePath, append: true, new UTF8Encoding(false));
        writer.WriteLine($"{date:dd.MM.yyyy}; {name}; Участники:");
    }

    /// <summary>
    /// Дозаписывает в файл участников мероприятия с их группами.
    /// </summary>
    public void AppendParticipants(IEnumerable<Student> participants)
    {
        EnsureDirectoryExists();

        using var writer = new StreamWriter(_filePath, append: true, new UTF8Encoding(false));

        foreach (Student student in participants)
        {
            writer.WriteLine($"    {student.FullName} ({student.Group})");
        }

        writer.WriteLine();
    }

    private void EnsureDirectoryExists()
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
