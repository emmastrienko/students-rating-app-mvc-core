using Microsoft.EntityFrameworkCore;
using StudentRatingMvcCore.Models;

namespace StudentRatingMvcCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Teachers
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { TeacherId = 1, FirstName = "Ivan", LastName = "Petrenko", MiddleName = "" },
                new Teacher { TeacherId = 2, FirstName = "Olena", LastName = "Sydorenko", MiddleName = "" }
            );

            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, FirstName = "Petro", LastName = "Ivanenko", MiddleName = "", Address = "Kyiv", Phone = "123-456-7890", BirthDate = new DateTime(2000, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                new Student { StudentId = 2, FirstName = "Maria", LastName = "Kovalenko", MiddleName = "", Address = "Lviv", Phone = "098-765-4321", BirthDate = new DateTime(2001, 3, 20, 0, 0, 0, DateTimeKind.Utc) },
                new Student { StudentId = 3, FirstName = "Anna", LastName = "Bondar", MiddleName = "", Address = "Odesa", Phone = "111-222-3333", BirthDate = new DateTime(2002, 7, 10, 0, 0, 0, DateTimeKind.Utc) },
                new Student { StudentId = 4, FirstName = "Dmytro", LastName = "Tkachenko", MiddleName = "", Address = "Kharkiv", Phone = "444-555-6666", BirthDate = new DateTime(1999, 11, 5, 0, 0, 0, DateTimeKind.Utc) },
                new Student { StudentId = 5, FirstName = "Kateryna", LastName = "Melnyk", MiddleName = "", Address = "Dnipro", Phone = "777-888-9999", BirthDate = new DateTime(2000, 9, 25, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Seed Subjects
            modelBuilder.Entity<Subject>().HasData(
                new Subject { SubjectId = 1, SubjectName = "Mathematics", MaxRating = 100, TeacherId = 1 },
                new Subject { SubjectId = 2, SubjectName = "Programming", MaxRating = 100, TeacherId = 1 },
                new Subject { SubjectId = 3, SubjectName = "English Language", MaxRating = 100, TeacherId = 2 },
                new Subject { SubjectId = 4, SubjectName = "History", MaxRating = 100, TeacherId = 2 }
            );

            // Seed Ratings
            modelBuilder.Entity<Rating>().HasData(
                new Rating { RatingId = 1, StudentId = 1, SubjectId = 1, RatingMonth = 11, RatingValue = 85 },
                new Rating { RatingId = 2, StudentId = 1, SubjectId = 2, RatingMonth = 11, RatingValue = 90 },
                new Rating { RatingId = 3, StudentId = 2, SubjectId = 1, RatingMonth = 11, RatingValue = 70 },
                new Rating { RatingId = 4, StudentId = 2, SubjectId = 4, RatingMonth = 11, RatingValue = 88 },
                new Rating { RatingId = 5, StudentId = 3, SubjectId = 1, RatingMonth = 11, RatingValue = 60 },
                new Rating { RatingId = 6, StudentId = 3, SubjectId = 3, RatingMonth = 11, RatingValue = 87 },
                new Rating { RatingId = 7, StudentId = 4, SubjectId = 3, RatingMonth = 11, RatingValue = 80 },
                new Rating { RatingId = 8, StudentId = 4, SubjectId = 2, RatingMonth = 11, RatingValue = 78 },
                new Rating { RatingId = 9, StudentId = 5, SubjectId = 2, RatingMonth = 11, RatingValue = 77 },
                new Rating { RatingId = 10, StudentId = 5, SubjectId = 3, RatingMonth = 11, RatingValue = 90 },
                new Rating { RatingId = 11, StudentId = 1, SubjectId = 1, RatingMonth = 10, RatingValue = 50 },
                new Rating { RatingId = 12, StudentId = 2, SubjectId = 1, RatingMonth = 10, RatingValue = 100 }
            );
        }
    }
}