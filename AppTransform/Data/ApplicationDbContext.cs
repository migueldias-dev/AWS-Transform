using System.IO;
using AppTransform.Models;
using Microsoft.EntityFrameworkCore;

namespace AppTransform.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Person> People { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var databasePath = Path.Combine(Directory.GetCurrentDirectory(), "Database", "app.db");
                Directory.CreateDirectory(Path.GetDirectoryName(databasePath));
                optionsBuilder.UseSqlite($"Data Source={databasePath}");
            }
        }
    }
}