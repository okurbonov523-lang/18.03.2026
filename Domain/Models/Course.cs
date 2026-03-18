using System;

namespace Domain.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Decription { get; set; }
    public decimal Free { get; set; }
    public bool HasDiscount { get; set; }

    public Course(int id, string title, string description, decimal free, bool hasdis)
    {
        Id = id ;
        Title = title;
        Decription = description;
        Free = free;
        HasDiscount = hasdis;
    }

    public void GetInfo()
    {
        System.Console.WriteLine($"{Id}, {Title}, {Decription}, {Free}, {HasDiscount}.");
    }
}
