using System;
using System.IO;

namespace Tasks
{
    internal static class DataPaths
    {
        public static string DataDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"); }
        }

        public static string StudentsFile
        {
            get { return Path.Combine(DataDirectory, "students.txt"); }
        }

        public static string EventsFile
        {
            get { return Path.Combine(DataDirectory, "events.txt"); }
        }
    }
}
