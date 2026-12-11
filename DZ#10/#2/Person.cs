namespace DZ_10._2
{
    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public override string ToString() => $"{Name}: {Hobby}"; 
    }
}
