namespace Tasks.Students;

/// <summary>
/// Розыгрыш участников мероприятия с учётом того, кто участвовал
/// в последних трёх мероприятиях.
/// </summary>
public static class EventDraw
{
    public static List<Student> DrawParticipants(
        IReadOnlyList<Student> students,
        int perGroup,
        IReadOnlyList<ScheduledEvent> recentEvents,
        Random random)
    {
        if (students is null)
        {
            throw new ArgumentNullException(nameof(students));
        }

        if (perGroup <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(perGroup), "Количество участников от группы должно быть положительным.");
        }

        var groups = students
            .GroupBy(student => student.Group)
            .OrderBy(group => group.Key, StringComparer.CurrentCulture)
            .ToList();

        if (groups.Count < 2)
        {
            throw new InvalidOperationException("Для розыгрыша нужно наличие как минимум двух групп.");
        }

        var result = new List<Student>();

        foreach (var group in groups)
        {
            var pool = group.ToList();

            if (pool.Count < perGroup)
            {
                throw new InvalidOperationException(
                    $"В группе «{group.Key}» недостаточно студентов: требуется {perGroup}, доступно {pool.Count}.");
            }

            for (int i = 0; i < perGroup; i++)
            {
                var weights = pool
                    .Select(student => CalculateWeight(student, recentEvents))
                    .ToList();

                double totalWeight = weights.Sum();
                double roll = random.NextDouble() * totalWeight;
                int chosenIndex = 0;

                for (; chosenIndex < pool.Count - 1; chosenIndex++)
                {
                    roll -= weights[chosenIndex];
                    if (roll < 0)
                    {
                        break;
                    }
                }

                result.Add(pool[chosenIndex]);
                pool.RemoveAt(chosenIndex);
            }
        }

        return result;
    }

    /// <summary>
    /// Чем меньше студент участвовал в последних трёх мероприятиях,
    /// тем больше его вес: 64, 16, 4 или 1.
    /// </summary>
    private static double CalculateWeight(Student student, IReadOnlyList<ScheduledEvent> recentEvents)
    {
        int participations = recentEvents.Count(
            scheduledEvent => scheduledEvent.Participants.Contains(student));

        return Math.Pow(4, 3 - participations);
    }
}
