using System.ComponentModel.DataAnnotations;

namespace StudentPortalConsole.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";
        public int YearsOfExperience { get; set; }
        public List<Course> Courses { get; set; } = new();

    }
}