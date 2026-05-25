using System.ComponentModel.DataAnnotations;

namespace laptrinhweb_buoi5.Models
{
    public class Grades
    {
        [Key]
        public int GradeId { get; set; }

        [Required]
        public string GradeName { get; set; } = string.Empty;

        public ICollection<Student>? Students { get; set; }
    }
}
