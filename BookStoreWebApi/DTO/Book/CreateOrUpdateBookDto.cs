using System.ComponentModel.DataAnnotations;

namespace BookStoreWebApi.DTO.Book
{
    public class CreateOrUpdateBookDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string? Genre { get; set; }

        public IFormFile? ImageFile { get; set; }

        public int Stock { get; set; }

       // public int? WriterId { get; set; }
    }

}
