using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace StudentPortalConsole.Models
{
    public class StudentPortalContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
        "Server=(localdb)\\MSSQLLocalDB;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");

            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Part D: Fluent API configuration for Student.FullName
            // Same rules as Data Annotations, but in code
            // If they disagree, Fluent API wins
            modelBuilder.Entity<Student>()
                .Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(100);

            // Part E: Configure the one-to-many relationship
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)          // Course has one Instructor
                .WithMany(i => i.Courses)           // Instructor has many Courses
                .HasForeignKey(c => c.InstructorId) // Foreign key property
                .OnDelete(DeleteBehavior.SetNull); 
        }
    }
}