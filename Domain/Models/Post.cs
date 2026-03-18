using System;

namespace Domain.Models;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Decription { get; set; }
    public int VoteAmount { get; set; }
    public DateTime CreateAt { get; set; }

    public Post(int id, string title, string description, int voteamout, DateTime create)
    {
        Id= id;
        Title =title;
        Decription = description;
        VoteAmount = voteamout;
        CreateAt = create;
    }
    public void GetInfo()
    {
        System.Console.WriteLine($"{Id}, {Title}, {Decription}, {VoteAmount}, {CreateAt}.");
    }
}
