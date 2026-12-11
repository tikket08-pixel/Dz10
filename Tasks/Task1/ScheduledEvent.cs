namespace Tasks.Students;

/// <summary>
/// Проведённое мероприятие и список его участников.
/// </summary>
public sealed record ScheduledEvent(DateTime Date, string Name, IReadOnlyList<Student> Participants);
