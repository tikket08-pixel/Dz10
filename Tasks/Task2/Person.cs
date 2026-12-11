namespace Tasks.Hobbies;

/// <summary>
/// Человек с увлечением и реакцией на подходящее событие.
/// </summary>
public sealed class Person
{
    private readonly string[] _keywords;

    public string Name { get; }
    public string Hobby { get; }
    public string Reaction { get; }

    public Person(string name, string hobby, string reaction, params string[] keywords)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(hobby))
        {
            throw new ArgumentException("Увлечение не может быть пустым.", nameof(hobby));
        }

        Name = name.Trim();
        Hobby = hobby.Trim();
        Reaction = reaction;
        _keywords = keywords.Length > 0 ? keywords : new[] { Hobby };
    }

    public bool IsInterestedIn(string eventName)
    {
        return _keywords.Any(keyword => eventName.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    public override string ToString()
    {
        return $"{Name} — хобби: {Hobby}";
    }
}
