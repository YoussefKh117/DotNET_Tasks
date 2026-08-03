/*
 * ================================================================
 * Lab 13 Reflection — Lab ID: 117
 * Name: Youssef Khaled
 * ================================================================
 * 
 * Part F — First Migration Questions
 * ================================================================
 * 
 * 1. Which tables will the Up method create?
 *    - Courses
 *    - Instructors
 *    - Students
 * 
 * 2. What column type did EF choose for Gpa, and what for FullName?
 *    - Gpa: float
 *    - FullName: nvarchar(max)
 * 
 * 3. Is FullName nullable?
 *    No. Set to "" in Student class, which tells EF this is required (NOT NULL)
 * 
 * 4. What would Down do if you ran it?
 *    Drops all three tables (Courses, Instructors, Students)
 * 
 * 5. What does Add-Migration actually do?
 *    Only generates migration code files. Does NOT create or modify the database.
 * 
 * 6. Two differences between EF-generated and hand-built tables:
 *    - EF automatically adds an Identity column (Id) as primary key
 *    - EF uses nvarchar(max) for strings instead of specific lengths
 * 
 * ================================================================
 * Part G — Email Property
 * ================================================================
 * 
 * Lab ID: 117 → 117 mod 3 = 0 → Email property
 * 
 * Migration command: Add-Migration AddEmailToStudent
 * 
 * What does the Up method do?
 *    ALTER TABLE Students ADD Email nvarchar(max) NULL
 *    This is additive - it adds a column to an existing table.
 * 
 * Why does this matter?
 *    The table already has 4 students. Adding a column is safe.
 *    Existing rows get NULL for the new column.
 * 
 * Row count after migration: 4 students (still present)
 * 
 * ================================================================
 * Part H — Query the Database
 * ================================================================
 * 
 * Same LINQ chain against the database:
 *    context.Students
 *        .Where(s => s.Gpa > 3.0)
 *        .OrderByDescending(s => s.Gpa)
 *        .Select(s => s.FullName)
 *        .ToList()
 * 
 * Results: Nada Samir, Yara Adel, Kareem Fouad
 * 
 * DB Average GPA: 3.35
 * DB Student Count: 4
 * 
 * Difference between these two lines:
 *    context.Students.Where(s => s.Gpa > 3.0).ToList()
 *    → Filter happens on the SERVER (SQL WHERE clause)
 * 
 *    context.Students.ToList().Where(s => s.Gpa > 3.0)
 *    → ALL students fetched from database, then filtered in MEMORY
 *    → Bad for performance with large tables!
 * 
 * ================================================================
 * Part I — Wrap-Up Reflection
 * ================================================================
 * 
 * My Three Derived Values:
 *    a) GPA Threshold (Part C):
 *       2.5 + ((117 mod 4) * 0.3) = 2.5 + (1 * 0.3) = 2.8
 * 
 *    b) Instructor Experience (Part D):
 *       (117 mod 5) + 3 = 2 + 3 = 5 years
 * 
 *    c) My Property (Part G):
 *       117 mod 3 = 0 → Email property
 * 
 * Why is a silently missing join row more dangerous than a crash?
 *    A crash tells you immediately something is wrong. You KNOW there is a problem.
 *    But an inner join that drops rows silently gives WRONG ANSWER without telling you.
 *    In Part D, Youssef was completely excluded from the results with no error or warning.
 *    Someone reading the output would think no one teaches Machine Learning.
 *    Wrong data is worse than no data - a crash forces you to fix it.
 * 
 * Why are Add-Migration and Update-Database separate commands?
 *    This is a safety feature. Add-Migration GENERATES the SQL code.
 *    Update-Database EXECUTES it. You can review what will change before applying.
 *    You can back up your database, test on a copy, or cancel if you see something wrong.
 * 
 * What is different about running LINQ against a database?
 *    The LINQ syntax is IDENTICAL. The difference is WHERE execution happens.
 *    Against a List, everything runs in memory.
 *    Against a database, EF Core translates LINQ to SQL and runs it on the SERVER.
 *    Deferred execution matters more because network round-trips are expensive.
 *    context.Students.Where(s => s.Gpa > 3.0).ToList() fetches only 3 students.
 *    context.Students.ToList() fetches ALL students, then filters in memory.
 *    On a real database with millions of rows, this is milliseconds vs minutes!
 * 
 * ================================================================
 */


/* ================================================================
 * Lab 13 Reflection — Lab ID: 117
 * Name: Youssef Khaled
 * ================================================================
 */

//1.Lab ID and Derived Values:
//   Lab ID: 117
//   Part C GPA(EF): 3.0 + ((117 mod 7) × 0.1)
//                  = 3.0 + (5 × 0.1)
//                  = 3.5
//   Part E OnDelete: 117 mod 2 = 1 → SetNull
//   Part F Extra Courses: (117 mod 3) + 2
//                        = 0 + 2
//                        = 2

//2. OnDelete Question (Part E):
//   SetNull requires the foreign key to be nullable (int? InstructorId)
//   When an instructor is deleted, their Courses' InstructorId becomes NULL.
//   This preserves the courses while removing the instructor reference.
//   The entity change: InstructorId changed from int to int?

//3. Migration Rollback:
//   No rollback needed - migrations applied successfully.
//   If needed, commands would be:
//   Update - Database < PreviousMigrationName >
//   Remove - Migration

//4.N + 1 vs Multiple Enumeration:
//   Both cause unnecessary work - multiple round-trips or iterations.
//   N+1: 1 + N queries to the database (without Include)
//   Multiple Enumeration: 3 iterations over the same data in memory
//   In Part F, without Include gave wrong counts (0 for all).
//   With Include gave 1 query with correct counts.
//   Fix: Use Include() or ToList() to cache results.
//   Common solution: eager loading(Include) or explicit loading.

//Done.