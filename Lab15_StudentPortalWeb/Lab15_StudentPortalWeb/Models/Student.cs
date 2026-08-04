using System.ComponentModel.DataAnnotations;

namespace Lab15_StudentPortalWeb.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";
        public int YearOfStudy { get; set; }
        public double Gpa { get; set; }

        // Lab ID: 117 → 117 mod 3 = 0 → Email
        public string? Email { get; set; }

    }
}