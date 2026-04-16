public class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }
    public int Age { get; set; }

    public Student(string name, int grade, int age)
    {
        Name = name;
        Grade = grade;
        Age = age;
    }
}

var students = new List<Student>
{
    new("Ava", 92, 20),
    new("Noah", 78, 21),
    new("Mia", 88, 19),
    new("Liam", 95, 22)
};

const int threshold = 85;
var results = students
    .Where(student => student.Grade >= threshold)
    .OrderByDescending(student => student.Grade)
    .ThenBy(student => student.Name);

Console.WriteLine($"Students with grade >= {threshold}:");
foreach (var student in results)
{
    Console.WriteLine($"{student.Name} - Grade: {student.Grade}, Age: {student.Age}");
}
