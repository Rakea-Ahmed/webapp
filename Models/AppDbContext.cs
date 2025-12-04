using System.Data.Entity;

namespace StudentRegistration.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection") { }

        public DbSet<Student> Students { get; set; }
    }
}