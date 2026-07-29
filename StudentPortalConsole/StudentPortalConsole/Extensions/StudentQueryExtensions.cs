using StudentPortalConsole.Models;

namespace StudentPortalConsole.Extensions
{
    // Part E.5 
    // Must be a top-level, non-generic, public static class 
    public static class StudentQueryExtensions
    {
        // MyTopStudents() — Part E.5
        // Threshold: 2.5 + ((117 mod 4) * 0.3) = 2.5 + (1 * 0.3) = 2.8
        // This is IMMEDIATE because it returns a filtered list, not a query.
        public static List<Student> MyTopStudents(this IEnumerable<Student> source)
        {
            return source.Where(s => s.Gpa >= 2.8).ToList(); // 117 mod 4 = 1 → 2.5 + 0.3 = 2.8
        }

        // HonorRoll from the lecture
        public static IEnumerable<Student> HonorRoll(this IEnumerable<Student> source)
        {
            return source.Where(s => s.Gpa >= 3.5);
        }
    }
}