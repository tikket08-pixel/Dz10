using System;

namespace Tasks.Hobbies
{
    public class Person
    {
        public string Name;
        public string Hobby;
        public string Reaction;
        private string _keyword;

        public Person(string name, string hobby, string reaction, string keyword)
        {
            if (name == null || name.Trim().Length == 0)
            {
                throw new ArgumentException("Имя не может быть пустым.", "name");
            }

            if (hobby == null || hobby.Trim().Length == 0)
            {
                throw new ArgumentException("Увлечение не может быть пустым.", "hobby");
            }

            Name = name.Trim();
            Hobby = hobby.Trim();
            Reaction = reaction;

            if (keyword == null || keyword.Trim().Length == 0)
            {
                _keyword = Hobby.ToLower();
            }
            else
            {
                _keyword = keyword.Trim().ToLower();
            }
        }

        public bool IsInterestedIn(string eventName)
        {
            if (eventName == null)
            {
                return false;
            }

            return eventName.ToLower().Contains(_keyword);
        }

        public override string ToString()
        {
            return Name + " — хобби: " + Hobby;
        }
    }
}
