namespace Domain;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(int id, string name, string? lastname, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public void GetInfo()
    {
        System.Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
    }
}
