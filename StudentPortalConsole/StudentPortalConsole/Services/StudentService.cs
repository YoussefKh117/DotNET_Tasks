using StudentPortalConsole.Models;

namespace StudentPortalConsole.Services
{
    public class StudentService
    {
        // Part C — FilterStudents with Func<>
        // GPA threshold: 2.5 + ((117 mod 4) * 0.3) = 2.5 + (1 * 0.3) = 2.8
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

        // Part C.2 — Named method
        // Threshold: 2.8
        public bool IsAboveMyThreshold(Student student)
        {
            return student.Gpa > 2.8; // 117 mod 4 = 1 → 2.5 + 0.3 = 2.8
        }

        // Part C.4 — ApplyToAll with Action<>
        public void ApplyToAll(List<Student> source, Action<Student> operation)
        {
            foreach (Student student in source)
            {
                operation(student);
            }
        }

        // Part D — Generic Method FindFirst<T>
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

        // Part D.5 — Fixed method with constraint
        public void PrintAllNames<T>(List<T> items) where T : Person
        {
            foreach (T item in items)
            {
                Console.WriteLine(item.FullName);
            }
        }

        // Seed data for the LINQ half
        public (List<Student> Students, List<Instructor> Instructors, List<Course> Courses) GetSeedData()
        {
            List<Student> students = new List<Student>
            {
                new Student { FullName = "Yara Adel",    YearOfStudy = 2, Gpa = 3.5 },
                new Student { FullName = "Omar Hesham",  YearOfStudy = 3, Gpa = 2.8 },
                new Student { FullName = "Nada Samir",   YearOfStudy = 1, Gpa = 3.9 },
                new Student { FullName = "Kareem Fouad", YearOfStudy = 4, Gpa = 3.2 }
            };

            List<Instructor> instructors = new List<Instructor>
            {
                new Instructor { FullName = "Hamdy",       YearsOfExperience = 10,
                                 AssignedCourseName = "Web Development Using .NET" },
                new Instructor { FullName = "Mona Khalil", YearsOfExperience = 6,
                                 AssignedCourseName = "Database Fundamentals" }
            };

            List<Course> courses = new List<Course>
            {
                new Course { CourseName = "Web Development Using .NET", Credits = 4 },
                new Course { CourseName = "Database Fundamentals",      Credits = 3 }
            };

            return (students, instructors, courses);
        }
    }
}