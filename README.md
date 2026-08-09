# 🎓 StudentPortalConsole — Project Structure

## From Lab 13 To end

---

## 📁 Project Structure

```
StudentPortalConsole/
│
├── Extensions/
│   └── StudentQueryExtensions.cs
│
├── Models/
│   ├── Student.cs
│   ├── Course.cs
│   ├── Instructor.cs
│   └── StudentPortalContext.cs
│
├── Services/
│   └── StudentService.cs
│
├── Program.cs
├── Reflection.cs
└── StudentPortalConsole.csproj
```

---

## 📂 Folder & File Descriptions

### Models/
Database entities and DbContext.

| File | Class | Description |
|------|-------|-------------|
| `Student.cs` | `Student` | Student entity with properties: Id, FullName, YearOfStudy, Gpa, Email |
| `Course.cs` | `Course` | Course entity with properties: Id, CourseName, Credits |
| `Instructor.cs` | `Instructor` | Instructor entity with properties: Id, FullName, YearsOfExperience, AssignedCourseName |
| `StudentPortalContext.cs` | `StudentPortalContext` | DbContext for EF Core; contains DbSets and connection string |

### Extensions/
Custom LINQ extension methods.

| File | Class | Description |
|------|-------|-------------|
| `StudentQueryExtensions.cs` | `StudentQueryExtensions` | Custom LINQ operators: MyTopStudents(), HonorRoll() |

### Services/
Business logic and helper methods.

| File | Class | Description |
|------|-------|-------------|
| `StudentService.cs` | `StudentService` | Filtering methods, seed data generation, generic finder methods |

### Root Files

| File | Description |
|------|-------------|
| `Program.cs` | Main entry point; contains all LINQ queries and application flow |
| `Reflection.cs` | Lab reflection answers (Part F, G, H, I) |
| `StudentPortalConsole.csproj` | Project file with EF Core package references |

---

## 📊 Class Relationships

```
┌──────────────────────────────────────────────────────────────────────┐
│                         STUDENTSERVICE                              │
│                    (Business Logic Layer)                           │
│                                                                      │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  GetSeedData()       →  (Students, Instructors, Courses)    │   │
│  │  FilterStudents()    →  Func<Student, bool> parameter        │   │
│  │  IsAboveMyThreshold() →  Named method (GPA > 2.8)            │   │
│  │  ApplyToAll()        →  Action<Student> parameter            │   │
│  │  FindFirst<T>()      →  Generic method (where T : class)    │   │
│  └──────────────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ uses
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│                              MODELS                                 │
│                         (Data Layer)                                │
│                                                                      │
│  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐  │
│  │     STUDENT      │  │     COURSE       │  │    INSTRUCTOR    │  │
│  ├──────────────────┤  ├──────────────────┤  ├──────────────────┤  │
│  │ + Id: int        │  │ + Id: int        │  │ + Id: int        │  │
│  │ + FullName: str  │  │ + CourseName:str │  │ + FullName: str  │  │
│  │ + YearOfStudy:int│  │ + Credits:int    │  │ + YearsExp: int  │  │
│  │ + Gpa: double    │  └──────────────────┘  │ + AssignedCrs:str│  │
│  │ + Email: str     │                         └──────────────────┘  │
│  └──────────────────┘                                               │
│                                    │                                │
│                                    ▼                                │
│              ┌─────────────────────────────────────┐               │
│              │    STUDENTPORTALCONTEXT             │               │
│              │     (EF Core DbContext)             │               │
│              ├─────────────────────────────────────┤               │
│              │ + Students: DbSet<Student>          │               │
│              │ + Courses: DbSet<Course>            │               │
│              │ + Instructors: DbSet<Instructor>    │               │
│              │ + OnConfiguring()                   │               │
│              └─────────────────────────────────────┘               │
└──────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ connects to
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│                           EXTENSIONS                               │
│                    (Custom LINQ Operators)                         │
│                                                                      │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │          STUDENTQUERYEXTENSIONS (static class)               │   │
│  ├──────────────────────────────────────────────────────────────┤   │
│  │ + MyTopStudents(this IEnumerable<Student>): List<Student>   │   │
│  │ + HonorRoll(this IEnumerable<Student>): IEnumerable         │   │
│  └──────────────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 📝 Class Summary Table

| Class | Namespace | Type | Purpose |
|-------|-----------|------|---------|
| `Student` | `StudentPortalConsole.Models` | Entity | Student data model |
| `Course` | `StudentPortalConsole.Models` | Entity | Course data model |
| `Instructor` | `StudentPortalConsole.Models` | Entity | Instructor data model |
| `StudentPortalContext` | `StudentPortalConsole.Models` | DbContext | Database context |
| `StudentQueryExtensions` | `StudentPortalConsole.Extensions` | Static | Custom LINQ methods |
| `StudentService` | `StudentPortalConsole.Services` | Service | Business logic |
| `Program` | `StudentPortalConsole` | Entry | Main application |
| `Reflection` | `StudentPortalConsole` | Documentation | Lab answers |

---

## 🔄 Application Flow Summary

```
Program.cs
    │
    ├──→ StudentService.GetSeedData()  →  Creates Lists
    │
    ├──→ LINQ In-Memory Queries
    │       ├── Aggregates (Count, Average, Max, Min, Any, All)
    │       ├── GroupBy (YearOfStudy, Computed Key)
    │       ├── Join (Method & Query Syntax)
    │       └── Deferred Execution Test
    │
    ├──→ StudentQueryExtensions.MyTopStudents()  →  Custom LINQ
    │
    └──→ StudentPortalContext
            ├── Migrations (InitialCreate, AddEmailToStudent)
            ├── Seed Data (if table empty)
            ├── LINQ Queries Against Database
            └── Aggregates From Database
```
## 🛠️ Technologies Used

| Technology | Version | Purpose |
|------------|---------|---------|
| **.NET** | 8.0 | Application framework |
| **C#** | 12.0 | Programming language |
| **Entity Framework Core** | 8.0 | ORM for database access |
| **SQL Server / LocalDB** | 2022 | Database engine |
| **LINQ** | - | Query language for data manipulation |
| **Visual Studio** | 2022 | IDE |
| **SSMS** | 2022 | Database management |
