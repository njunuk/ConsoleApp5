using System;
namespace ConsoleApp5.Entities
{
    public class Title
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Duration { get; set; } = 0!;
    }
}