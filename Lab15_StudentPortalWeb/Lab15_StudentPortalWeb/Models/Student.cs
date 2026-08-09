using System.ComponentModel.DataAnnotations;

namespace Lab15_StudentPortalWeb.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Range(1, 4, ErrorMessage = "Year must be between 1 and 4")]
        public int YearOfStudy { get; set; }

        [Range(2.3, 4.0, ErrorMessage = "GPA must be >= 2.3")]
        public double Gpa { get; set; }

        // Lab ID: 117 → 117 mod 3 = 0 → Email
        public string? Email { get; set; }

    }
}