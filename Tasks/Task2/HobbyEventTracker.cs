using System;
using System.Collections.Generic;

namespace Tasks.Hobbies
{
    public class HobbyEventTracker
    {
        private Person[] _people;

        public HobbyEventTracker(Person[] people)
        {
            if (people == null)
            {
                throw new ArgumentNullException("people");
            }

            _people = people;
        }

        public void PrintPeople()
        {
            for (int i = 0; i < _people.Length; i++)
            {
                Console.WriteLine("  " + _people[i].ToString());
            }
        }

        public List<Person> FindInterested(string eventName)
        {
            List<Person> interested = new List<Person>();

            if (eventName == null || eventName.Trim().Length == 0)
            {
                return interested;
            }

            for (int i = 0; i < _people.Length; i++)
            {
                if (_people[i].IsInterestedIn(eventName))
                {
                    interested.Add(_people[i]);
                }
            }

            return interested;
        }

        public void PrintReactions(string eventName)
        {
            List<Person> interested = FindInterested(eventName);

            if (interested.Count == 0)
            {
                Console.WriteLine("Событие «" + eventName + "» никого не заинтересовало.");
                return;
            }

            Console.WriteLine("Реакции на событие:");

            for (int i = 0; i < interested.Count; i++)
            {
                Console.WriteLine("  " + interested[i].Name + " (" + interested[i].Hobby + "): " + interested[i].Reaction);
            }
        }
    }
}
