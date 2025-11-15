using System.ComponentModel.DataAnnotations;

namespace BookStoreWebApi.Models
{
    public class Book
    {

        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }


        [StringLength(50)]
        public string Genre { get; set; }

        [StringLength(255)]
        public string? CoverImage { get; set; }

        public int Stock { get; set; } = 0;

        [Required]
        public int WriterId { get; set; }

        public virtual Writer Writer { get; set; }
    }
}
