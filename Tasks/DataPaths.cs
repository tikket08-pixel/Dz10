namespace Tasks;

internal static class DataPaths
{
    public static string DataDirectory { get; } = ResolveDataDirectory();
    public static string StudentsFile => Path.Combine(DataDirectory, "students.txt");
    public static string EventsFile => Path.Combine(DataDirectory, "events.txt");

    private static string ResolveDataDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Tasks.csproj")))
            {
                return Path.Combine(directory.FullName, "Data");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}
