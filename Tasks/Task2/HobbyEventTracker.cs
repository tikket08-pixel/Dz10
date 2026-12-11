namespace Tasks.Hobbies;

/// <summary>
/// Отслеживание событий по увлечениям людей.
/// </summary>
public sealed class HobbyEventTracker
{
    private readonly IReadOnlyList<Person> _people;

    public HobbyEventTracker(IReadOnlyList<Person> people)
    {
        _people = people ?? throw new ArgumentNullException(nameof(people));
    }

    public void PrintPeople()
    {
        foreach (Person person in _people)
        {
            Console.WriteLine($"  {person}");
        }
    }

    public IReadOnlyList<Person> FindInterested(string eventName)
    {
        if (string.IsNullOrWhiteSpace(eventName))
        {
            return Array.Empty<Person>();
        }

        return _people
            .Where(person => person.IsInterestedIn(eventName))
            .ToList();
    }

    public void PrintReactions(string eventName)
    {
        IReadOnlyList<Person> interested = FindInterested(eventName);

        if (interested.Count == 0)
        {
            Console.WriteLine($"Событие «{eventName}» никого не заинтересовало.");
            return;
        }

        Console.WriteLine("Реакции на событие:");
        foreach (Person person in interested)
        {
            Console.WriteLine($"  {person.Name} ({person.Hobby}): {person.Reaction}");
        }
    }
}
