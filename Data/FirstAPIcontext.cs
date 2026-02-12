using Microsoft.EntityFrameworkCore;
using MyFirstAPI.Models;
 

namespace MyFirstAPI.Data
{
    public class FirstAPIcontext : DbContext
    {
        public FirstAPIcontext(DbContextOptions<FirstAPIcontext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasIndex(student => student.StudentID)
                .IsUnique();

            modelBuilder.Entity<Student>()
                .Property(student => student.GPA)
                .HasPrecision(3, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}

