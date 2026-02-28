using ConsoleApp5.Entities;
using EFCoreIntro;
using Microsoft.EntityFrameworkCore;
using System;

class Program
{
    static void AddUser()
    {
        Console.Write("Input Name: ");
        string n = Console.ReadLine();
        Console.Write("Input Login: ");
        string l = Console.ReadLine();
        Console.Write("Input Password: ");
        string p = Console.ReadLine();
        AppDbContext db = new AppDbContext();
        User user = new User()
        {
            Name = n,
            Login = l,
            Password = p
        };
        db.Users.Add(user);
        db.SaveChanges();
    }
    static void ListUser()
    {
        AppDbContext db = new AppDbContext();
        foreach (var u in db.Users)
        {
            Console.WriteLine(u.Id +": "+ u.Name);
        }
    }
    static void Main(string[] args)
    {
        while (true) {
            Console.Write("1 to add a new user; 2 to list all users; 0 to quit");
            int ch1 = int.Parse(Console.ReadLine());
            if (ch1 == 0)
            {
                break;
            }
            if (ch1 == 1)
            {
                AddUser();
            }
            if (ch1 == 2)
            {
                ListUser();
            }
        }
    }
}