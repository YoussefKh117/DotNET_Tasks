using StudentPortalConsole.Models;

namespace StudentPortalConsole.Services
{
    public class StudentService
    {
        // =========================================================
        // PART C — FilterStudents with Func<>
        // GPA threshold for LINQ Part C: 2.8
        // (117 mod 4 = 1 → 2.5 + 0.3 = 2.8)
        // =========================================================
        public List<Student> FilterStudents(List<Student> source, Func<Student, bool> condition)
        {
            List<Student> result = new List<Student>();
            foreach (Student student in source)
            {
                if (condition(student))
                {
                    result.Add(student);
                }
            }
            return result;
        }

        // =========================================================
        // PART C.2 — Named method
        // Threshold: 2.8 (LINQ Part C)
        // =========================================================
        public bool IsAboveMyThreshold(Student student)
        {
            return student.Gpa > 2.8; // 117 mod 4 = 1 → 2.5 + 0.3 = 2.8
        }

        // =========================================================
        // PART C.4 — ApplyToAll with Action<>
        // =========================================================
        public void ApplyToAll(List<Student> source, Action<Student> operation)
        {
            foreach (Student student in source)
            {
                operation(student);
            }
        }

        // =========================================================
        // PART D — Generic Method FindFirst<T>
        // =========================================================
        public T? FindFirst<T>(List<T> items, Func<T, bool> condition) where T : class
        {
            foreach (T item in items)
            {
                if (condition(item))
                {
                    return item;
                }
            }
            return null;
        }

        // =========================================================
        // PART D.5 — Print all names with constraint
        // =========================================================
        public void PrintAllNames<T>(List<T> items) where T : IHasFullName
        {
            foreach (T item in items)
            {
                Console.WriteLine(item.FullName);
            }
        }

        // =========================================================
        // Seed data for the LINQ half (Lab 13 & Part B-E)
        // =========================================================
        public static (List<Student>, List<Instructor>, List<Course>) GetSeedData()
        {
            var students = new List<Student>
            {
                new Student { FullName = "Yara Adel", YearOfStudy = 2, Gpa = 3.5 },
                new Student { FullName = "Omar Hesham", YearOfStudy = 3, Gpa = 2.8 },
                new Student { FullName = "Nada Samir", YearOfStudy = 1, Gpa = 3.9 },
                new Student { FullName = "Youssef Khaled", YearOfStudy = 4, Gpa = 3.9 }
            };

            var instructors = new List<Instructor>
            {
                new Instructor { FullName = "Hamdy", YearsOfExperience = 10 },
                new Instructor { FullName = "Mona Khalil", YearsOfExperience = 6 }
            };

            var courses = new List<Course>
            {
                new Course { CourseName = "Web Development Using .NET", Credits = 4 },
                new Course { CourseName = "Database Fundamentals", Credits = 3 }
            };

            return (students, instructors, courses);
        }

        // =========================================================
        // Database seed helpers for Lab 14
        // =========================================================
        public static List<Student> GetDatabaseSeedStudents()
        {
            return new List<Student>
            {
                new Student { FullName = "Yara Adel", YearOfStudy = 2, Gpa = 3.5 },
                new Student { FullName = "Omar Hesham", YearOfStudy = 3, Gpa = 2.8 },
                new Student { FullName = "Nada Samir", YearOfStudy = 1, Gpa = 3.9 },
                new Student { FullName = "Kareem Fouad", YearOfStudy = 4, Gpa = 3.2 }
            };
        }

        public static List<Instructor> GetDatabaseSeedInstructors()
        {
            return new List<Instructor>
            {
                new Instructor { FullName = "Hamdy", YearsOfExperience = 10 },
                new Instructor { FullName = "Mona Khalil", YearsOfExperience = 6 }
            };
        }

        public static List<Course> GetDatabaseSeedCourses()
        {
            return new List<Course>
            {
                new Course { CourseName = "Web Development Using .NET", Credits = 4 },
                new Course { CourseName = "Database Fundamentals", Credits = 3 }
            };
        }
    }

    // =========================================================
    // Interface for PrintAllNames<T> constraint
    // =========================================================
    public interface IHasFullName
    {
        string FullName { get; set; }
    }
}