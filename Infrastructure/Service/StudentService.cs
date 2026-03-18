using System;
using Domain.Models;

namespace Infrastructure.Service;

public class StudentService
{
    private List<Student> students = new List<Student>();
    private int nextId = 1;
    public void Create(Student student)
    {
        student.Id = nextId;
        nextId++;
        students.Add(student);
    }
    public List<Student> GetAll()
    {
        return students;
    }

    public Student GetById(int id)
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

    public bool Update(int id, string newname, string newlastname, DateTime newbirth, string newadredd)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
            {
                students[i].FirstName = newname;
                students[i].LastName = newlastname;
                students[i].Address = newadredd;
                students[i].BirthDate = newbirth;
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
}
