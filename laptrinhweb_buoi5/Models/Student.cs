using System.ComponentModel.DataAnnotations;

namespace laptrinhweb_buoi5.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        public int GradeId { get; set; }

        public Grades? Grade { get; set; }
    }
}
