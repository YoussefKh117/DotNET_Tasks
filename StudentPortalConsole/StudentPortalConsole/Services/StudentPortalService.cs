using Microsoft.EntityFrameworkCore;
using StudentPortalConsole.Models;

namespace StudentPortalConsole.Services
{
    public class StudentPortalService
    {
        private readonly StudentPortalContext _context;

        public StudentPortalService(StudentPortalContext context)
        {
            _context = context;
        }

        // Part C: Read
        public async Task<Student> GetStudentByNameAsync(string name)
        {
            return await _context.Students
                .FirstAsync(s => s.FullName == name);
        }

        // Part C: Create
        public async Task<Student> AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        // Part C: Update
        public async Task UpdateStudentAsync(Student student)
        {
            await _context.SaveChangesAsync();
        }

        // Part C: Delete
        public async Task DeleteStudentAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        // Part E: Link Course to Instructor
        public async Task LinkCourseToInstructorAsync(int courseId, int instructorId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                course.InstructorId = instructorId;
                await _context.SaveChangesAsync();
            }
        }

        // Part F: Get Instructors with Courses
        public async Task<List<Instructor>> GetInstructorsWithCoursesAsync()
        {
            return await _context.Instructors
                .Include(i => i.Courses)
                .ToListAsync();
        }
    }
}