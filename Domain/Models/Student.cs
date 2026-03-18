using System;

namespace Domain.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Address { get; set; }

    public Student(int id, string name, string lastname, DateTime birthdate, string addres)
    {
        Id = id;
        FirstName = name;
        LastName = lastname;
        BirthDate = birthdate;
        Address = addres;
    }

    public void GetInfo()
    {
        System.Console.WriteLine($"Id: {Id}, Name: {FirstName}, LastName: {LastName}, BirthDay: {BirthDate}, Addres: {Address}.");
    }
}
