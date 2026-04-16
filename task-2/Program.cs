public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {Age} years old.");
    }
}

var people = new List<Person>
{
    new("Ava", 21),
    new("Noah", 28),
    new("Mia", 19)
};

foreach (var person in people)
{
    person.Introduce();
}
