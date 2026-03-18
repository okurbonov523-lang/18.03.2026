using System;

namespace Domain.Models;

public class Teacher
{
    public int Id { get; set; }
    public string FirtsName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public int ExperienceAmount { get; set; }

    public Teacher(int id, string name, string lastname, string position, int experience)
    {
        Id = id;
        FirtsName = name;
        LastName = lastname;
        Position = position;
        ExperienceAmount = experience;
    }

    public void GetInfo()
    {
        System.Console.WriteLine($"ID: {Id}, Name: {FirtsName}, LastName: {LastName}, Position: {Position}, Experince: {ExperienceAmount}.");
    }
}
