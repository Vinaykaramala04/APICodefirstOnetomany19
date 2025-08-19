using APICodefirstonetomany.Models;
using Microsoft.EntityFrameworkCore;

namespace APICodefirstonetomany.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public virtual DbSet<Teacher> Teachers { get; set; }
        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One-to-Many relationship
            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Students)
                .WithOne(s => s.Teacher)
                .HasForeignKey(s => s.TeacherId);


            //hasdata - seeding of data
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { TeacherId = 1, Name = "John Doe", Subject = "Mathematics" },
                new Teacher { TeacherId = 2, Name = "Jane Smith", Subject = "Science" }
            );
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Alice", Age = 20, TeacherId = 1 },
                new Student { StudentId = 2, Name = "Bob", Age = 22, TeacherId = 1 },
                new Student { StudentId = 3, Name = "Charlie", Age = 21, TeacherId = 2 }
            );
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { TeacherId = 3, Name = "Mark", Subject = "History" }
            );
        }
    }
}
