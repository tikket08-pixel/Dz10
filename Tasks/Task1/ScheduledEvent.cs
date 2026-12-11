namespace Tasks.Students;

public sealed record ScheduledEvent(DateTime Date, string Name, IReadOnlyList<Student> Participants);
