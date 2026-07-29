using Microsoft.EntityFrameworkCore;
using StudentPortalConsole.Extensions;
using StudentPortalConsole.Models;
using StudentPortalConsole.Services;

namespace StudentPortalConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var service = new StudentService();
            var (students, instructors, courses) = service.GetSeedData();

            // =========================================================
            // Part B — Predict-the-Output (Answers)
            // =========================================================
            Console.WriteLine("===== Part B — Predict-the-Output =====");
            Console.WriteLine("B1. Count: 0, Any: False, Average: throws InvalidOperationException");
            Console.WriteLine("    because Average cannot be computed on an empty collection.");
            Console.WriteLine();
            Console.WriteLine("B2. Prints: 2 3 1 4 (in first-encountered order, not sorted)");
            Console.WriteLine("    because GroupBy does NOT sort the groups.");
            Console.WriteLine();
            Console.WriteLine("B3. Prints: 3 because deferred execution includes the");
            Console.WriteLine("    newly added student in the query result. The query runs");
            Console.WriteLine("    when Count() is called, AFTER the new student was added.");
            Console.WriteLine();

            // =========================================================
            // Part C — Aggregates and Grouping
            // =========================================================
            Console.WriteLine("===== Part C — Aggregates and Grouping =====");
            Console.WriteLine($"GPA Threshold: 2.8 (117 mod 4 = 1 → 2.5 + 0.3)");
            Console.WriteLine();

            // Part C.1 — Seven aggregates
            Console.WriteLine("-- Seven Aggregates --");
            Console.WriteLine($"Total students: {students.Count()}");
            Console.WriteLine($"Students above threshold: {students.Count(s => s.Gpa > 2.8)}");
            Console.WriteLine($"Average GPA: {students.Average(s => s.Gpa):F2}");
            Console.WriteLine($"Highest GPA: {students.Max(s => s.Gpa)}");
            Console.WriteLine($"Lowest GPA: {students.Min(s => s.Gpa)}");
            Console.WriteLine($"Any student below 2.0: {students.Any(s => s.Gpa < 2.0)}");
            Console.WriteLine($"All students at or above 2.0: {students.All(s => s.Gpa >= 2.0)}");
            Console.WriteLine();

            // Part C.2 — Trigger the empty-collection exception
            Console.WriteLine("-- Empty Collection Exception --");
            List<Student> emptyStudents = new List<Student>();
            Console.WriteLine($"Empty count: {emptyStudents.Count()}"); // Safe: 0
            Console.WriteLine($"Empty any: {emptyStudents.Any()}");     // Safe: False

            // This line throws InvalidOperationException
            // Console.WriteLine($"Empty average: {emptyStudents.Average(s => s.Gpa)}");
            // ERROR: System.InvalidOperationException: Sequence contains no elements

            // Part C.3 — Fix with a guard
            if (emptyStudents.Any())
            {
                Console.WriteLine($"Empty average: {emptyStudents.Average(s => s.Gpa):F2}");
            }
            else
            {
                Console.WriteLine("Empty average: skipped — collection is empty");
            }
            Console.WriteLine();

            // Part C.4 — Group by year of study
            Console.WriteLine("-- Grouped by year of study --");
            var byYear = students.GroupBy(s => s.YearOfStudy);
            foreach (var group in byYear)
            {
                Console.WriteLine($"Year {group.Key}: {group.Count()} student(s)");
                foreach (Student student in group)
                {
                    Console.WriteLine($"   {student.FullName}");
                }
            }
            // Groups came out in order: 2, 3, 1, 4 (first-encountered order, NOT sorted)
            Console.WriteLine("Note: Groups are in FIRST-ENCOUNTERED order, not sorted.");
            Console.WriteLine("      This is because GroupBy does NOT sort the groups.");
            Console.WriteLine();

            // Part C.5 — Group by computed key (using threshold)
            Console.WriteLine("-- Grouped by computed key (Above/Below Threshold) --");
            // Threshold: 2.8
            var byThreshold = students.GroupBy(s => s.Gpa >= 2.8 ? "Above Threshold" : "Below Threshold");
            foreach (var group in byThreshold)
            {
                Console.WriteLine($"{group.Key}: {group.Count()} student(s)");
                foreach (Student student in group)
                {
                    Console.WriteLine($"   {student.FullName} (GPA: {student.Gpa:F2})");
                }
            }
            Console.WriteLine();

            // Part C.6 — Group by year sorted by key
            Console.WriteLine("-- Grouped by year, sorted by key --");
            var byYearSorted = students.GroupBy(s => s.YearOfStudy).OrderBy(g => g.Key);
            foreach (var group in byYearSorted)
            {
                Console.WriteLine($"Year {group.Key}: {group.Count()} student(s)");
                foreach (Student student in group)
                {
                    Console.WriteLine($"   {student.FullName}");
                }
            }
            Console.WriteLine("Added OrderBy(g => g.Key) to sort the groups.");
            Console.WriteLine();

            // =========================================================
            // Part D — Join and Its Silent Failure
            // =========================================================
            Console.WriteLine("===== Part D — Join =====");
            Console.WriteLine($"Instructor Experience Value: 5 years ((117 mod 5) + 3 = 2 + 3)");
            Console.WriteLine();

            // Part D.1 — Join in method syntax
            Console.WriteLine("-- Join (method syntax) --");
            var teachingMethod = instructors.Join(
                courses,
                instructor => instructor.AssignedCourseName,
                course => course.CourseName,
                (instructor, course) => $"{instructor.FullName} teaches {course.CourseName} ({course.Credits} credits)");

            foreach (string line in teachingMethod)
            {
                Console.WriteLine($"   {line}");
            }
            Console.WriteLine();

            // Part D.2 — Join in query syntax
            Console.WriteLine("-- Join (query syntax) --");
            var teachingQuery = from instructor in instructors
                                join course in courses on instructor.AssignedCourseName equals course.CourseName
                                select $"{instructor.FullName} teaches {course.CourseName} ({course.Credits} credits)";

            foreach (string line in teachingQuery)
            {
                Console.WriteLine($"   {line}");
            }
            Console.WriteLine();

            // Part D.3 — Add instructor representing yourself
            Console.WriteLine("-- Adding self-instructor (Youssef) --");
            Instructor youssef = new Instructor
            {
                FullName = "Youssef",
                YearsOfExperience = 5, // (117 mod 5) + 3 = 2 + 3 = 5
                AssignedCourseName = "Machine Learning" // This course does NOT exist
            };
            instructors.Add(youssef);
            Console.WriteLine($"Added instructor: {youssef.FullName} with {youssef.YearsOfExperience} years experience");
            Console.WriteLine($"Assigned to: {youssef.AssignedCourseName} (does not exist in courses list)");
            Console.WriteLine();

            // Part D.4 — Re-run join and count
            Console.WriteLine("-- Re-running join --");
            int instructorsCount = instructors.Count;
            var teachingWithYoussef = instructors.Join(
                courses,
                instructor => instructor.AssignedCourseName,
                course => course.CourseName,
                (instructor, course) => $"{instructor.FullName} teaches {course.CourseName}");

            Console.WriteLine($"Instructors in: {instructorsCount}");
            Console.WriteLine($"Rows out: {teachingWithYoussef.Count()}");
            Console.WriteLine();

            // Part D.4 — Explanation
            Console.WriteLine("-- Explanation --");
            Console.WriteLine("Why are the numbers different?");
            Console.WriteLine("   The join is an INNER JOIN. It only returns rows where");
            Console.WriteLine("   there is a matching course. Youssef's AssignedCourseName");
            Console.WriteLine("   is 'Machine Learning', but no course with that name exists.");
            Console.WriteLine("   So Youssef is SILENTLY excluded. No error, no warning.");
            Console.WriteLine("   This is why inner joins are dangerous - they hide missing data.");
            Console.WriteLine();

            // Remove self-instructor
            instructors.Remove(youssef);

            // Part D.5 — What join would include missing rows?
            Console.WriteLine("-- Part D.5: Left Join --");
            Console.WriteLine("To include rows even when there is no match, use a LEFT JOIN.");
            Console.WriteLine("In LINQ: GroupJoin + SelectMany, or use the DefaultIfEmpty pattern.");
            Console.WriteLine();

            // =========================================================
            // Part E — Deferred Execution and Your Own Operator
            // =========================================================
            Console.WriteLine("===== Part E — Deferred Execution =====");
            Console.WriteLine();

            // Part E.1 — Prove deferred execution
            Console.WriteLine("-- Proving Deferred Execution --");
            Console.WriteLine("Prediction: The query will include Layla because it hasn't");
            Console.WriteLine("            executed yet when she is added.");
            Console.WriteLine();

            var deferredQuery = students.Where(s => s.Gpa > 3.0);
            students.Add(new Student { FullName = "Layla Mostafa", YearOfStudy = 2, Gpa = 3.7 });
            Console.WriteLine($"Deferred count (includes Layla): {deferredQuery.Count()}"); // 4
            students.RemoveAt(students.Count - 1); // Remove Layla
            Console.WriteLine("Prediction was CORRECT! Deferred execution included the new student.");
            Console.WriteLine();

            // Part E.3 — Multiple enumeration bug
            Console.WriteLine("-- Multiple Enumeration Bug --");
            var highAchievers = students.Where(s => s.Gpa > 3.0);
            Console.WriteLine($"Count (run 1): {highAchievers.Count()}");
            foreach (Student student in highAchievers) // Run 2
            {
                Console.WriteLine($"   {student.FullName}");
            }
            Console.WriteLine($"Average (run 3): {highAchievers.Average(s => s.Gpa):F2}");
            Console.WriteLine("The filtering runs 3 times here (count, foreach, average).");
            Console.WriteLine();

            // Part E.4 — Fix the bug
            Console.WriteLine("-- Fixed with ToList() --");
            var highAchieversFixed = students.Where(s => s.Gpa > 3.0).ToList();
            Console.WriteLine($"Fixed count: {highAchieversFixed.Count}");
            foreach (Student student in highAchieversFixed)
            {
                Console.WriteLine($"   {student.FullName}");
            }
            Console.WriteLine($"Fixed average: {highAchieversFixed.Average(s => s.Gpa):F2}");
            Console.WriteLine("ToList() forces immediate execution, so the query runs once.");
            Console.WriteLine();

            // Part E.5 — Custom extension method
            Console.WriteLine("-- MyTopStudents() extension method --");
            var topStudents = students
                .MyTopStudents() // Our custom method - threshold 2.8
                .OrderBy(s => s.FullName)
                .Select(s => s.FullName)
                .ToList();

            foreach (string name in topStudents)
            {
                Console.WriteLine($"   {name}");
            }
            Console.WriteLine();

            // Part E.6 — Is MyTopStudents deferred or immediate?
            Console.WriteLine("-- Part E.6: MyTopStudents is IMMEDIATE --");
            Console.WriteLine("Because it returns a List<Student> (calls ToList() internally).");
            Console.WriteLine("This means it executes the query right away, not when enumerated.");
            Console.WriteLine();

            // =========================================================
            // Part F — First Migration (Instructions + Comments)
            // =========================================================
            Console.WriteLine("===== Part F — First Migration =====");
            Console.WriteLine("Run these commands in Package Manager Console:");
            Console.WriteLine("   Add-Migration InitialCreate");
            Console.WriteLine("   Update-Database");
            Console.WriteLine();
            Console.WriteLine("Then check SSMS to see the database and tables.");
            Console.WriteLine();

            // =========================================================
            // Blocks 4-5 — EF Core against the real database
            // =========================================================
            Console.WriteLine("===== Blocks 4-5: EF Core =====");
            Console.WriteLine("(Requires Add-Migration InitialCreate + Update-Database first)");

            try
            {
                using (var context = new StudentPortalContext())
                {
                    // Part G.1 — Seed the database first
                    if (!context.Students.Any())
                    {
                        context.Students.Add(new Student { FullName = "Yara Adel", YearOfStudy = 2, Gpa = 3.5 });
                        context.Students.Add(new Student { FullName = "Omar Hesham", YearOfStudy = 3, Gpa = 2.8 });
                        context.Students.Add(new Student { FullName = "Nada Samir", YearOfStudy = 1, Gpa = 3.9 });
                        context.Students.Add(new Student { FullName = "Kareem Fouad", YearOfStudy = 4, Gpa = 3.2 });
                        context.SaveChanges();
                        Console.WriteLine("Seeded 4 students into the database.");
                    }

                    // Part H.2 — Query the database with LINQ
                    var dbTopNames = context.Students
                        .Where(s => s.Gpa > 3.0)
                        .OrderByDescending(s => s.Gpa)
                        .Select(s => s.FullName)
                        .ToList();

                    Console.WriteLine("-- From the DATABASE (same chain as the Warm-Up) --");
                    foreach (string name in dbTopNames)
                    {
                        Console.WriteLine($"   {name}");
                    }
                    // → Nada Samir, Yara Adel, Kareem Fouad

                    // Part H.3 — Aggregates against the database
                    Console.WriteLine($"   DB average GPA: {context.Students.Average(s => s.Gpa):F2}");
                    Console.WriteLine($"   DB student count: {context.Students.Count()}");
                    Console.WriteLine();

                    // Part H.4 — Difference between two lines
                    Console.WriteLine("-- Part H.4: Two Different Approaches --");
                    Console.WriteLine("   context.Students.Where(s => s.Gpa > 3.0).ToList()");
                    Console.WriteLine("   → Filter happens on the SERVER (SQL WHERE clause)");
                    Console.WriteLine();
                    Console.WriteLine("   context.Students.ToList().Where(s => s.Gpa > 3.0)");
                    Console.WriteLine("   → ALL students are fetched, then filtered in MEMORY");
                    Console.WriteLine("   → This is BAD for performance with large tables!");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("EF section could not run:");
                Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}");
                Console.WriteLine("  Most likely causes, in order:");
                Console.WriteLine("   1. Migration not applied — run Add-Migration then Update-Database");
                Console.WriteLine("   2. Wrong Server= in the connection string (check against SSMS)");
                Console.WriteLine("   3. Missing TrustServerCertificate=True");
            }

            Console.WriteLine();
            Console.WriteLine("Done.");
        }
    }
}