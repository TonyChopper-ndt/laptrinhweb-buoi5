using System.ComponentModel.DataAnnotations;

namespace laptrinhweb_buoi5.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên chủ đề không được để trống")]
        [Display(Name = "Tên chủ đề")]
        public string CategoryName { get; set; } = string.Empty;

        public ICollection<Book>? Books { get; set; }
    }
}
