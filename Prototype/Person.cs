namespace JsonPrototype
{
    [System.Serializable]
    public class Person : Object, IPrototype<Person>
    {
        public Person()
        {
            Age = 0;
            FullName = string.Empty;
        }
        public Person(string fullName, int age)
        {
            Age = age;
            FullName = fullName;
        }
        public int Age { get; set; }
        public string FullName { get; set; }
        public void ShowInfo()
        {
            System.Console.WriteLine($"I'm {FullName} and {Age} years old.");
        }
        public Person Clone()
        {
            return ((Person)MemberwiseClone());
        }
        public Person DeepCopy()
        {
            return (Clone());
        }
    }
}
