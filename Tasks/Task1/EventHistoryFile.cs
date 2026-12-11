using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Tasks.Students
{
    public class EventHistoryFile
    {
        private string _filePath;

        public EventHistoryFile(string filePath)
        {
            _filePath = filePath;
        }

        public string FilePath
        {
            get { return _filePath; }
        }

        public List<ScheduledEvent> LoadAll()
        {
            List<ScheduledEvent> events = new List<ScheduledEvent>();

            if (!File.Exists(_filePath))
            {
                return events;
            }

            string[] lines = File.ReadAllLines(_filePath);
            int i = 0;

            while (i < lines.Length)
            {
                string line = lines[i].Trim();

                if (line.Length == 0)
                {
                    i++;
                    continue;
                }

                string[] parts = line.Split(';');
                DateTime date;

                if (parts.Length < 2 ||
                    !DateTime.TryParseExact(parts[0].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    i++;
                    continue;
                }

                string eventName = parts[1].Trim();
                List<Student> participants = new List<Student>();
                i++;

                while (i < lines.Length && lines[i].Length > 0 && char.IsWhiteSpace(lines[i][0]))
                {
                    string participantLine = lines[i].Trim();
                    int separatorIndex = participantLine.LastIndexOf(" (");

                    if (separatorIndex > 0 && participantLine.EndsWith(")"))
                    {
                        string fullName = participantLine.Substring(0, separatorIndex).Trim();
                        string group = participantLine.Substring(separatorIndex + 2, participantLine.Length - separatorIndex - 3).Trim();

                        if (fullName.Length > 0 && group.Length > 0)
                        {
                            participants.Add(new Student(fullName, group));
                        }
                    }

                    i++;
                }

                events.Add(new ScheduledEvent(date, eventName, participants));
            }

            return events;
        }

        public List<ScheduledEvent> LoadLast(int count)
        {
            List<ScheduledEvent> lastEvents = new List<ScheduledEvent>();

            if (count <= 0)
            {
                return lastEvents;
            }

            List<ScheduledEvent> events = LoadAll();

            for (int i = 0; i < events.Count - 1; i++)
            {
                for (int j = 0; j < events.Count - 1 - i; j++)
                {
                    if (events[j].Date > events[j + 1].Date)
                    {
                        ScheduledEvent temp = events[j];
                        events[j] = events[j + 1];
                        events[j + 1] = temp;
                    }
                }
            }

            int start = events.Count - count;
            if (start < 0)
            {
                start = 0;
            }

            for (int i = start; i < events.Count; i++)
            {
                lastEvents.Add(events[i]);
            }

            return lastEvents;
        }

        public void CreateEvent(DateTime date, string name)
        {
            EnsureDirectoryExists();

            using (StreamWriter writer = new StreamWriter(_filePath, true))
            {
                writer.WriteLine(date.ToString("dd.MM.yyyy") + "; " + name + "; Участники:");
            }
        }

        public void AppendParticipants(List<Student> participants)
        {
            EnsureDirectoryExists();

            using (StreamWriter writer = new StreamWriter(_filePath, true))
            {
                for (int i = 0; i < participants.Count; i++)
                {
                    writer.WriteLine("    " + participants[i].FullName + " (" + participants[i].Group + ")");
                }

                writer.WriteLine();
            }
        }

        private void EnsureDirectoryExists()
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (directory != null && directory.Length > 0)
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
