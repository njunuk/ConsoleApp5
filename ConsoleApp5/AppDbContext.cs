using ConsoleApp5.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace EFCoreIntro
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Database=newdbmovies;TrustServerCertificate=true";
        public DbSet<User> Users { get; set; }
        public DbSet<Title> Titles { get; set; }
        public AppDbContext()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}