using System;
using System.Collections.Generic;

namespace Tasks.Students
{
    public class ScheduledEvent
    {
        public DateTime Date;
        public string Name;
        public List<Student> Participants;

        public ScheduledEvent(DateTime date, string name, List<Student> participants)
        {
            Date = date;
            Name = name;
            Participants = participants;
        }
    }
}
