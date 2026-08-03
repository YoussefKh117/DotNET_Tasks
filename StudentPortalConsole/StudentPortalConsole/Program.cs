using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPortalConsole.Extensions;
using StudentPortalConsole.Models;
using StudentPortalConsole.Services;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // =========================================================
            // Lab 14 — EF Core: CRUD, Relationships, and Loading
            // Student: Youssef Khaled
            // Lab ID: 117
            // =========================================================

            // PART A — Setup Confirmation
            // Ran Session_14_PreInit.sql in SSMS:
            //   - Database found: ITI_StudentPortalDB_EF
            //   - Students table: 4 rows (Nada Samir, Yara Adel, Kareem Fouad, + 1 more)
            //   - AssignedCourseName column: present (before Part E removes it)
            //   - Migrations already applied: 2 (InitialCreate, AddEmailToStudent)


            Console.WriteLine("===== LAB 14 — EF Core CRUD, Relationships, and Loading =====");
            Console.WriteLine($"Student: Youssef Khaled");
            Console.WriteLine($"Lab ID: 117");
            Console.WriteLine($"Part C GPA (EF): 3.5 (117 mod 7 = 5 → 3.0 + 0.5)");
            Console.WriteLine($"Part E OnDelete: SetNull (117 mod 2 = 1)");
            Console.WriteLine($"Part F Extra Courses: 2 (117 mod 3 = 0 → 0 + 2)");
            Console.WriteLine();

            try
            {
                using (var context = new StudentPortalContext())
                {
                    // =========================================================
                    // PART B — Predict-the-Output (Lab 14 Version)
                    // =========================================================
                    Console.WriteLine("===== Part B — Predict-the-Output =====");
                    Console.WriteLine("(Answers written BEFORE running)");
                    Console.WriteLine();

                    // B1: What is in the database after this runs?
                    Console.WriteLine("B1. var s = await context.Students.FirstAsync(x => x.Id == 1);");
                    Console.WriteLine("    s.Gpa = 3.99;");
                    Console.WriteLine("    Console.WriteLine(s.Gpa);");
                    Console.WriteLine("    Answer: Prints 3.99, but database still has old GPA.");
                    Console.WriteLine("    Reason: SaveChangesAsync() was never called.");
                    Console.WriteLine("    Database remains unchanged until SaveChangesAsync().");
                    Console.WriteLine();

                    // B2: Instructor.Courses initialized to new(), lazy loading disabled
                    Console.WriteLine("B2. var instructors = await context.Instructors.ToListAsync();");
                    Console.WriteLine("    foreach (var i in instructors)");
                    Console.WriteLine("        Console.WriteLine($\"{i.FullName}: {i.Courses.Count}\");");
                    Console.WriteLine("    Answer: Prints 'InstructorName: 0' for all instructors.");
                    Console.WriteLine("    Reason: Courses is initialized to new empty List<Course>().");
                    Console.WriteLine("    Lazy loading is disabled, so navigation properties aren't loaded.");
                    Console.WriteLine();

                    // B3: AsNoTracking and SaveChanges
                    Console.WriteLine("B3. var s = await context.Students.AsNoTracking().FirstAsync();");
                    Console.WriteLine("    s.Gpa = 2.0;");
                    Console.WriteLine("    await context.SaveChangesAsync();");
                    Console.WriteLine("    Answer: Nothing changes in the database.");
                    Console.WriteLine("    Reason: AsNoTracking() disables change tracking.");
                    Console.WriteLine("    EF doesn't know the entity was modified, so SaveChanges does nothing.");
                    Console.WriteLine("    Dangerous because it gives false confidence that data was saved.");
                    Console.WriteLine();

                    // =========================================================
                    // PART C — Aggregates and Grouping (Threshold: 3.5)
                    // =========================================================
                    Console.WriteLine("===== Part C — Aggregates and Grouping =====");
                    Console.WriteLine($"GPA Threshold: 3.5 (Lab ID 117 → 3.0 + (5 × 0.1))");
                    Console.WriteLine();

                    // Get students from database
                    var dbStudents = await context.Students.ToListAsync();

                    if (dbStudents.Any())
                    {
                        // Seven Aggregates
                        Console.WriteLine("-- Seven Aggregates --");
                        Console.WriteLine($"Total students: {dbStudents.Count()}");
                        Console.WriteLine($"Students above 3.5: {dbStudents.Count(s => s.Gpa > 3.5)}");
                        Console.WriteLine($"Average GPA: {dbStudents.Average(s => s.Gpa):F2}");
                        Console.WriteLine($"Highest GPA: {dbStudents.Max(s => s.Gpa)}");
                        Console.WriteLine($"Lowest GPA: {dbStudents.Min(s => s.Gpa)}");
                        Console.WriteLine($"Any student below 2.0: {dbStudents.Any(s => s.Gpa < 2.0)}");
                        Console.WriteLine($"All students at or above 2.0: {dbStudents.All(s => s.Gpa >= 2.0)}");
                        Console.WriteLine();

                        // Empty Collection
                        Console.WriteLine("-- Empty Collection Exception --");
                        List<Student> empty = new List<Student>();
                        Console.WriteLine($"Empty count: {empty.Count()}");
                        Console.WriteLine($"Empty any: {empty.Any()}");
                        Console.WriteLine("Empty average: skipped — collection is empty (guarded with Any())");
                        Console.WriteLine();

                        // Group by year
                        Console.WriteLine("-- Grouped by year of study --");
                        var byYear = dbStudents.GroupBy(s => s.YearOfStudy);
                        foreach (var group in byYear)
                        {
                            Console.WriteLine($"Year {group.Key}: {group.Count()} student(s)");
                            foreach (Student student in group)
                            {
                                Console.WriteLine($"   {student.FullName}");
                            }
                        }
                        Console.WriteLine("Note: Groups are in FIRST-ENCOUNTERED order, not sorted.");
                        Console.WriteLine();

                        // Group by computed key
                        Console.WriteLine($"-- Grouped by computed key (Above/Below {3.5} Threshold) --");
                        var byThreshold = dbStudents.GroupBy(s => s.Gpa >= 3.5 ? "Above Threshold" : "Below Threshold");
                        foreach (var group in byThreshold)
                        {
                            Console.WriteLine($"{group.Key}: {group.Count()} student(s)");
                            foreach (Student student in group)
                            {
                                Console.WriteLine($"   {student.FullName} (GPA: {student.Gpa:F2})");
                            }
                        }
                        Console.WriteLine();

                        // Group by year sorted
                        Console.WriteLine("-- Grouped by year, sorted by key --");
                        var byYearSorted = dbStudents.GroupBy(s => s.YearOfStudy).OrderBy(g => g.Key);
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
                    }

                    // =========================================================
                    // PART C — Full CRUD, Async, Verified (Fingerprinted)
                    // =========================================================
                    Console.WriteLine("===== PART C: Full CRUD Operations =====");
                    Console.WriteLine("(CHECK SSMS after each step)");
                    Console.WriteLine();

                    // 1. READ - Nada Samir
                    Console.WriteLine("-- 1. READ: Nada Samir --");
                    var nada = await context.Students.FirstOrDefaultAsync(s => s.FullName == "Nada Samir");
                    if (nada != null)
                    {
                        Console.WriteLine($"   Found: {nada.FullName} — GPA {nada.Gpa:F2}");
                        Console.WriteLine("   CHECK SSMS: GPA is 3.9 (unchanged)");
                        Console.WriteLine();

                        // 2. UPDATE (without save)
                        Console.WriteLine("-- 2. UPDATE (without save) --");
                        double originalGpa = nada.Gpa;
                        nada.Gpa = 3.5; // Derived value
                        Console.WriteLine($"   After assignment in C#: {nada.FullName} — GPA {nada.Gpa:F2}");
                        Console.WriteLine("   CHECK SSMS: GPA is still " + originalGpa + " (not changed yet)");
                        Console.WriteLine("   Why different? SaveChangesAsync() hasn't been called.");
                        Console.WriteLine("   EF tracks the change locally but hasn't sent it to database.");
                        Console.WriteLine();

                        // 3. UPDATE (with save)
                        Console.WriteLine("-- 3. UPDATE (with save) --");
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   After save: {nada.FullName} — GPA {nada.Gpa:F2}");
                        Console.WriteLine("   CHECK SSMS: GPA is now 3.5");
                        Console.WriteLine("   EF knew to update only GPA because it tracks changes.");
                        Console.WriteLine("   EF compares current values against snapshot from load.");
                        Console.WriteLine();

                        // 4. CREATE
                        Console.WriteLine("-- 4. CREATE: Youssef Khaled --");
                        var newStudent = new Student
                        {
                            FullName = "Youssef Khaled",
                            YearOfStudy = 2,
                            Gpa = 3.5
                        };
                        Console.WriteLine($"   Before save - Id: {newStudent.Id} (0 - database will assign it)");
                        await context.Students.AddAsync(newStudent);
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   After save - Id: {newStudent.Id} (assigned by database)");
                        Console.WriteLine("   CHECK SSMS: Youssef Khaled appears with auto-generated Id");
                        Console.WriteLine();

                        // 5. UPDATE YearOfStudy
                        Console.WriteLine("-- 5. UPDATE YearOfStudy to 3 --");
                        newStudent.YearOfStudy = 3;
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   Updated: {newStudent.FullName} — Year {newStudent.YearOfStudy}");
                        Console.WriteLine("   CHECK SSMS: YearOfStudy is now 3");
                        Console.WriteLine();

                        // 6. DELETE
                        Console.WriteLine("-- 6. DELETE: Youssef Khaled --");
                        context.Students.Remove(newStudent);
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   Deleted: {newStudent.FullName}");
                        Console.WriteLine("   Remove() has no async version because it only marks for deletion.");
                        Console.WriteLine("   The actual database work happens in SaveChangesAsync().");
                        Console.WriteLine("   CHECK SSMS: Youssef Khaled is gone");
                        Console.WriteLine();
                    }

                    // =========================================================
                    // PART D — Constraints, Both Ways
                    // =========================================================
                    Console.WriteLine("===== PART D: Constraints =====");
                    Console.WriteLine("(Both Data Annotations and Fluent API configured)");
                    Console.WriteLine();

                    // Prove constraint works
                    Console.WriteLine("-- Proving [Required] constraint --");
                    try
                    {
                        var broken = new Student { FullName = null!, YearOfStudy = 2, Gpa = 3.0 };
                        await context.Students.AddAsync(broken);
                        await context.SaveChangesAsync();
                        Console.WriteLine("❌ Saved NULL name - constraint not working!");
                    }
                    catch (DbUpdateException ex)
                    {
                        Console.WriteLine($"✅ Rejected NULL FullName: {ex.Message}");
                        Console.WriteLine("   Exception type: DbUpdateException");
                        Console.WriteLine("   The [Required] attribute created a NOT NULL constraint.");
                        foreach (var entry in context.ChangeTracker.Entries<Student>()
                                                     .Where(e => e.State == EntityState.Added))
                        {
                            entry.State = EntityState.Detached;
                        }
                    }
                    Console.WriteLine();

                    // =========================================================
                    // PART E — The Real Relationship (Fingerprinted)
                    // =========================================================
                    Console.WriteLine("===== PART E: The Real Relationship =====");
                    Console.WriteLine($"OnDelete: SetNull (117 mod 2 = 1)");
                    Console.WriteLine($"FK Type: int? (nullable)");
                    Console.WriteLine();

                    // Get Hamdy and Web Course
                    var hamdy = await context.Instructors.FirstOrDefaultAsync(i => i.FullName == "Hamdy");
                    var webCourse = await context.Courses
                        .FirstOrDefaultAsync(c => c.CourseName == "Web Development Using .NET");

                    // 6. Link course to Hamdy
                    if (hamdy != null && webCourse != null)
                    {
                        Console.WriteLine("-- Linking Web Development course to Hamdy --");
                        webCourse.InstructorId = hamdy.Id;
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   Linked '{webCourse.CourseName}' to {hamdy.FullName}");
                        Console.WriteLine("   CHECK SSMS: InstructorId column now has Hamdy's Id");
                    }
                    Console.WriteLine();

                    // 7. Prove FK constraint
                    Console.WriteLine("-- Proving FOREIGN KEY constraint --");
                    try
                    {
                        var orphan = new Course
                        {
                            CourseName = "AI and Machine Learning",
                            Credits = 4,
                            InstructorId = 9999 // Non-existent instructor
                        };
                        await context.Courses.AddAsync(orphan);
                        await context.SaveChangesAsync();
                        Console.WriteLine("❌ Orphan course saved - FK constraint not working!");
                    }
                    catch (DbUpdateException ex)
                    {
                        Console.WriteLine($"✅ Rejected InstructorId 9999 - FOREIGN KEY constraint enforced");
                        Console.WriteLine($"   Error: {ex.Message}");
                        Console.WriteLine("   Compare to AssignedCourseName:");
                        Console.WriteLine("   - It would have accepted 'Machine Learning' with no validation");
                        Console.WriteLine("   - The FK constraint ensures data integrity at database level");
                        foreach (var entry in context.ChangeTracker.Entries<Course>()
                                                     .Where(e => e.State == EntityState.Added))
                        {
                            entry.State = EntityState.Detached;
                        }
                    }
                    Console.WriteLine();

                    // Create extra courses for Hamdy (Part F.1)
                    Console.WriteLine($"-- Creating {2} extra courses for Hamdy --");
                    for (int i = 1; i <= 2; i++)
                    {
                        var extraCourse = new Course
                        {
                            CourseName = $"Advanced Topic {i}",
                            Credits = 3,
                            InstructorId = hamdy?.Id
                        };
                        await context.Courses.AddAsync(extraCourse);
                    }
                    await context.SaveChangesAsync();
                    Console.WriteLine($"   Created {2} extra courses for Hamdy");
                    Console.WriteLine("   CHECK SSMS: New courses appear with Hamdy's InstructorId");
                    Console.WriteLine();

                    // =========================================================
                    // PART F — Loading Strategies and N+1
                    // =========================================================
                    Console.WriteLine("===== PART F: Loading Strategies =====");
                    Console.WriteLine("(Check console for SQL logs from EF)");
                    Console.WriteLine();

                    // 3. WITHOUT Include
                    Console.WriteLine("-- 3. WITHOUT Include (Navigation not loaded) --");
                    var bareInstructors = await context.Instructors.ToListAsync();
                    foreach (var i in bareInstructors)
                    {
                        Console.WriteLine($"  {i.FullName}: {i.Courses.Count} course(s)");
                    }
                    Console.WriteLine("   Counts are 0 because Courses navigation property is not loaded.");
                    Console.WriteLine("   CHECK SQL LOG: 1 query (SELECT * FROM Instructors)");
                    Console.WriteLine();

                    // 4. WITH Include
                    Console.WriteLine("-- 4. WITH Include (Eager Loading) --");
                    var withCourses = await context.Instructors
                        .Include(i => i.Courses)
                        .ToListAsync();

                    foreach (var i in withCourses)
                    {
                        Console.WriteLine($"  {i.FullName}: {i.Courses.Count} course(s)");
                        foreach (var c in i.Courses)
                        {
                            Console.WriteLine($"     {c.CourseName} ({c.Credits} credits)");
                        }
                    }
                    Console.WriteLine("   Counts are now correct because Courses were eager-loaded.");
                    Console.WriteLine("   CHECK SQL LOG: 1 query with LEFT JOIN");
                    Console.WriteLine();

                    // 5. Explain duplicate rows
                    Console.WriteLine("-- 5. Why Include returns more rows --");
                    Console.WriteLine("   The Include version returns more rows because of the LEFT JOIN.");
                    Console.WriteLine("   Each instructor row is repeated for each course they teach.");
                    Console.WriteLine("   EF handles duplicates by creating the object graph.");
                    Console.WriteLine("   Example: 1 instructor with 3 courses → 3 rows returned");
                    Console.WriteLine("   EF combines them into 1 instructor with 3 courses in memory.");
                    Console.WriteLine();

                    // 6. Explicit Loading
                    Console.WriteLine("-- 6. Explicit Loading --");
                    var oneInstructor = await context.Instructors.FirstOrDefaultAsync();
                    if (oneInstructor != null)
                    {
                        Console.WriteLine($"   Before explicit load: {oneInstructor.FullName} - {oneInstructor.Courses.Count} courses");
                        await context.Entry(oneInstructor)
                            .Collection(i => i.Courses)
                            .LoadAsync();
                        Console.WriteLine($"   After explicit load: {oneInstructor.FullName} - {oneInstructor.Courses.Count} courses");
                        Console.WriteLine("   CHECK SQL LOG: 2 queries (1 for instructor, 1 for courses)");
                        Console.WriteLine("   Explicit loading gives you control over when to load.");
                    }
                    Console.WriteLine();

                    // 7. AsNoTracking
                    Console.WriteLine("-- 7. AsNoTracking (Read-Only) --");
                    var readOnlyStudents = await context.Students
                        .AsNoTracking()
                        .ToListAsync();

                    Console.WriteLine($"   Loaded {readOnlyStudents.Count} students without tracking");

                    var firstStudent = readOnlyStudents.FirstOrDefault();
                    if (firstStudent != null)
                    {
                        double originalGpa2 = firstStudent.Gpa;
                        firstStudent.Gpa = 2.0;
                        await context.SaveChangesAsync();
                        Console.WriteLine($"   Changed GPA to {firstStudent.Gpa}, but SaveChanges() did nothing.");
                        Console.WriteLine($"   CHECK SSMS: GPA is still {originalGpa2:F2} (unchanged)");
                        Console.WriteLine("   AsNoTracking means no change tracking, so updates are ignored.");
                        Console.WriteLine("   This is the WRONG choice when you need to update data.");
                    }
                    Console.WriteLine();

                    // N+1 Summary
                    Console.WriteLine("-- N+1 Problem Summary --");
                    Console.WriteLine("   Without Include: 1 query for instructors, 0 for courses (shows 0)");
                    Console.WriteLine("   With Include: 1 query with LEFT JOIN (correct)");
                    Console.WriteLine("   Explicit Loading: 2 queries (instructor + courses)");
                    Console.WriteLine("   The N+1 problem would be: 1 + N queries where N = number of instructors.");
                    Console.WriteLine("   This is same issue as multiple enumeration in memory.");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("EF section could not run:");
                Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}");
                Console.WriteLine("  Most likely causes:");
                Console.WriteLine("   1. Migration not applied — run Add-Migration then Update-Database");
                Console.WriteLine("   2. Wrong Server= in the connection string");
                Console.WriteLine("   3. Missing TrustServerCertificate=True");
                Console.WriteLine("   4. Database doesn't exist or connection refused");
            }

            // =========================================================
            // PART G — Wrap-Up Reflection
            // =========================================================
            Console.WriteLine();
            Console.WriteLine("===== PART G: Wrap-Up Reflection =====");
            Console.WriteLine();
            Console.WriteLine("1. Lab ID and Derived Values:");
            Console.WriteLine("   Lab ID: 117");
            Console.WriteLine("   Part C GPA (EF): 3.0 + ((117 mod 7) × 0.1)");
            Console.WriteLine("                  = 3.0 + (5 × 0.1)");
            Console.WriteLine("                  = 3.5");
            Console.WriteLine("   Part E OnDelete: 117 mod 2 = 1 → SetNull");
            Console.WriteLine("   Part F Extra Courses: (117 mod 3) + 2");
            Console.WriteLine("                        = 0 + 2");
            Console.WriteLine("                        = 2");
            Console.WriteLine();
            Console.WriteLine("2. OnDelete Question (Part E):");
            Console.WriteLine("   SetNull requires the foreign key to be nullable (int? InstructorId)");
            Console.WriteLine("   When an instructor is deleted, their Courses' InstructorId becomes NULL.");
            Console.WriteLine("   This preserves the courses while removing the instructor reference.");
            Console.WriteLine("   The entity change: InstructorId changed from int to int?");
            Console.WriteLine();
            Console.WriteLine("3. Migration Rollback:");
            Console.WriteLine("   No rollback needed - migrations applied successfully.");
            Console.WriteLine("   If needed, commands would be:");
            Console.WriteLine("   Update-Database <PreviousMigrationName>");
            Console.WriteLine("   Remove-Migration");
            Console.WriteLine();
            Console.WriteLine("4. N+1 vs Multiple Enumeration:");
            Console.WriteLine("   Both cause unnecessary work - multiple round-trips or iterations.");
            Console.WriteLine("   N+1: 1 + N queries to the database (without Include)");
            Console.WriteLine("   Multiple Enumeration: 3 iterations over the same data in memory");
            Console.WriteLine("   In Part F, without Include gave wrong counts (0 for all).");
            Console.WriteLine("   With Include gave 1 query with correct counts.");
            Console.WriteLine("   Fix: Use Include() or ToList() to cache results.");
            Console.WriteLine("   Common solution: eager loading (Include) or explicit loading.");
            Console.WriteLine();

            Console.WriteLine("Done.");
        }
    }
}