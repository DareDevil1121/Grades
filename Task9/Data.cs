using System.Collections.Generic;
using System.Data.Entity;

namespace GradesApp
{
    public class Student { public int Id { get; set; } public string Name { get; set; } }

    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
        public virtual ICollection<Grade> Grades { get; set; }
    }

    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Score { get; set; }
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }

    public class SchoolContext : DbContext
    {
        static SchoolContext() { Database.SetInitializer(new SchoolInit()); }
        public SchoolContext() : base(@"Server=(localdb)\MSSQLLocalDB;Database=GradesEfDb;Integrated Security=True") { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(DbModelBuilder mb)
        {
            // Qiyməti olan fənn silinə bilməz
            mb.Entity<Grade>().HasRequired(g => g.Course).WithMany(c => c.Grades)
              .HasForeignKey(g => g.CourseId).WillCascadeOnDelete(false);
        }
    }

    public class SchoolInit : CreateDatabaseIfNotExists<SchoolContext>
    {
        protected override void Seed(SchoolContext db)
        {
            db.Students.AddRange(new[] { new Student { Name = "Aysel" }, new Student { Name = "Murad" } });
            db.Courses.AddRange(new[] { new Course { Name = "Riyaziyyat", Credits = 6 },
                                        new Course { Name = "Proqramlaşdırma", Credits = 8 } });
        }
    }
}