using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        private static List<Student> _inMemoryStudents = new List<Student>();
        private static int _nextId = 1;
        private static object _lock = new object();

        public ApplicationDbContext() : base("name=DefaultConnection")
        {
            // Disable database initialization
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public DbSet<Student> Students { get; set; }

        // Override SaveChanges to work with in-memory collection
        public override int SaveChanges()
        {
            lock (_lock)
            {
                var addedEntries = ChangeTracker.Entries<Student>()
                    .Where(e => e.State == EntityState.Added)
                    .Select(e => e.Entity)
                    .ToList();

                var modifiedEntries = ChangeTracker.Entries<Student>()
                    .Where(e => e.State == EntityState.Modified)
                    .Select(e => e.Entity)
                    .ToList();

                var deletedEntries = ChangeTracker.Entries<Student>()
                    .Where(e => e.State == EntityState.Deleted)
                    .Select(e => e.Entity)
                    .ToList();

                foreach (var student in addedEntries)
                {
                    if (student.Id == 0)
                    {
                        student.Id = _nextId++;
                    }
                    _inMemoryStudents.Add(student);
                }

                foreach (var student in modifiedEntries)
                {
                    var existing = _inMemoryStudents.FirstOrDefault(s => s.Id == student.Id);
                    if (existing != null)
                    {
                        existing.Name = student.Name;
                        existing.Age = student.Age;
                        existing.Class = student.Class;
                        existing.Email = student.Email;
                    }
                }

                foreach (var student in deletedEntries)
                {
                    var existing = _inMemoryStudents.FirstOrDefault(s => s.Id == student.Id);
                    if (existing != null)
                    {
                        _inMemoryStudents.Remove(existing);
                    }
                }

                return addedEntries.Count + modifiedEntries.Count + deletedEntries.Count;
            }
        }

        // Helper method to get all students from in-memory collection
        public List<Student> GetAllStudents()
        {
            lock (_lock)
            {
                return _inMemoryStudents.ToList();
            }
        }

        // Helper method to find a student by ID
        public Student FindStudent(int id)
        {
            lock (_lock)
            {
                return _inMemoryStudents.FirstOrDefault(s => s.Id == id);
            }
        }

        // Helper method to add a student
        public void AddStudent(Student student)
        {
            lock (_lock)
            {
                if (student.Id == 0)
                {
                    student.Id = _nextId++;
                }
                _inMemoryStudents.Add(student);
            }
        }

        // Helper method to update a student
        public void UpdateStudent(Student student)
        {
            lock (_lock)
            {
                var existing = _inMemoryStudents.FirstOrDefault(s => s.Id == student.Id);
                if (existing != null)
                {
                    existing.Name = student.Name;
                    existing.Age = student.Age;
                    existing.Class = student.Class;
                    existing.Email = student.Email;
                }
            }
        }

        // Helper method to remove a student
        public void RemoveStudent(Student student)
        {
            lock (_lock)
            {
                var existing = _inMemoryStudents.FirstOrDefault(s => s.Id == student.Id);
                if (existing != null)
                {
                    _inMemoryStudents.Remove(existing);
                }
            }
        }
    }
}
