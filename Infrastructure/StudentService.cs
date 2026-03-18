using System;
using System.Security.Cryptography;
using Domain;

namespace Infrastructure;

public class StudentService
{
    private List<Student> students = new List<Student>();
    private int nextId = 1;
    public void Create(Student student)
    {
        student.Id = nextId;
        nextId++;
        students.Add(student);
        System.Console.WriteLine($"Student: {student.Name} added with id: {student.Id}");
    }

    public List<Student> GetAll()
    {
        return students;
    }
    public Student GetStudent(int id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
            {
                return students[i];
            }
        }
        return null;
    }
    public bool Update(int id, string newName, int newAge)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
            {
                students[i].Name = newName;
                students[i].Age = newAge;
                return true;
            }
        }
        return false;
    }
    public bool Delete(int id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
            {
                students.RemoveAt(i);
                return true;
            }
        }
        return false;
    }
    public int Count()
    {
        return students.Count;
    }
}
