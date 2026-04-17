var people = new List<Person>
{
    new("p1", 21),
    new("p2", 28),
    new("p3", 19)
};

foreach (var person in people)
{
    person.Introduce();
}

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
