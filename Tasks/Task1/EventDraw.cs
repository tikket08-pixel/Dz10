using System;
using System.Collections.Generic;

namespace Tasks.Students
{
    public static class EventDraw
    {
        public static List<Student> DrawParticipants(
            List<Student> students,
            int perGroup,
            List<ScheduledEvent> recentEvents,
            Random random)
        {
            if (students == null)
            {
                throw new ArgumentNullException("students");
            }

            if (perGroup <= 0)
            {
                throw new ArgumentOutOfRangeException("perGroup", "Количество участников от группы должно быть положительным.");
            }

            List<string> groupNames = new List<string>();

            for (int i = 0; i < students.Count; i++)
            {
                if (!groupNames.Contains(students[i].Group))
                {
                    groupNames.Add(students[i].Group);
                }
            }

            groupNames.Sort();

            if (groupNames.Count < 2)
            {
                throw new InvalidOperationException("Для розыгрыша нужно наличие как минимум двух групп.");
            }

            List<Student> result = new List<Student>();

            for (int g = 0; g < groupNames.Count; g++)
            {
                string groupName = groupNames[g];
                List<Student> pool = new List<Student>();

                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].Group == groupName)
                    {
                        pool.Add(students[i]);
                    }
                }

                if (pool.Count < perGroup)
                {
                    throw new InvalidOperationException(
                        "В группе «" + groupName + "» недостаточно студентов: требуется " + perGroup + ", доступно " + pool.Count + ".");
                }

                for (int n = 0; n < perGroup; n++)
                {
                    int totalWeight = 0;

                    for (int i = 0; i < pool.Count; i++)
                    {
                        totalWeight += CalculateWeight(pool[i], recentEvents);
                    }

                    int roll = random.Next(totalWeight);
                    int chosenIndex = 0;
                    int sum = 0;

                    for (int i = 0; i < pool.Count; i++)
                    {
                        sum += CalculateWeight(pool[i], recentEvents);

                        if (roll < sum)
                        {
                            chosenIndex = i;
                            break;
                        }
                    }

                    result.Add(pool[chosenIndex]);
                    pool.RemoveAt(chosenIndex);
                }
            }

            return result;
        }

        private static int CalculateWeight(Student student, List<ScheduledEvent> recentEvents)
        {
            int participations = 0;

            for (int i = 0; i < recentEvents.Count; i++)
            {
                List<Student> participants = recentEvents[i].Participants;

                for (int j = 0; j < participants.Count; j++)
                {
                    if (participants[j].FullName == student.FullName && participants[j].Group == student.Group)
                    {
                        participations++;
                        break;
                    }
                }
            }

            if (participations == 0)
            {
                return 64;
            }

            if (participations == 1)
            {
                return 16;
            }

            if (participations == 2)
            {
                return 4;
            }

            return 1;
        }
    }
}
