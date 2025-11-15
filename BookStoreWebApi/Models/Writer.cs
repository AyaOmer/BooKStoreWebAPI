using System.ComponentModel.DataAnnotations;

namespace BookStoreWebApi.Models
{
    public class Writer
    {
        [Key]
        public int WriterId { get; set; }

        [Required]
        public string UserId { get; set; }

        public int TotalBooks { get; set; } = 0;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual List<Book>? Books { get; set; }
    }
}
