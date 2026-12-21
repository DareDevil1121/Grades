using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.VisualBasic.Devices;

namespace GradesApp
{
    public class CourseRepository
    {
        public List<Course> GetAll(bool byCredits = false)
        {
            using (var db = new SchoolContext())
                return (byCredits ? db.Courses.OrderByDescending(c => c.Credits)
                                  : db.Courses.OrderBy(c => c.Name)).ToList();
        }
        public void Add(Course course)
        {
            using (var db = new SchoolContext()) { db.Courses.Add(course); db.SaveChanges(); }
        }
        public void Update(Course course)
        {
            using (var db = new SchoolContext())
            {
                db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var db = new SchoolContext())
            {
                var c = db.Courses.Find(id);
                if (c == null) return;
                db.Courses.Remove(c);
                db.SaveChanges();
            }
        }
        public int Count()
        {
            using (var db = new SchoolContext()) return db.Courses.Count();
        }
    }
}