using Azure.Core;
using BookStoreWebApi.DTO.Book;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;

namespace BookStoreWebApi.Services.implementation
{
    public class BookServices : IBookServices
    {
        private readonly IRepositry<Book> _bookRepo;
        private readonly IRepositry<Writer> _writerRepo;

        public BookServices(IRepositry<Book> bookRepo, IRepositry<Writer> writerRepo)
        {
            _bookRepo = bookRepo;
            _writerRepo = writerRepo;
        }
        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepo.findAsync(id);
            if (book == null) return null;
            var writerName = await _bookRepo.GetWriterName(book.WriterId);
            return new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Description = book.Description,
                Price = book.Price,
                Genre = book.Genre,
                CoverImage = book.CoverImage,
                Stock = book.Stock,
                WriterName = writerName
            };
        }
        public async Task<bool> AddBookAsync(string userId,CreateOrUpdateBookDto model)
        {
            var writer = await _writerRepo.FindWriterAsync(userId);

            if (writer == null)
                throw new Exception("Writer profile not found for this user.");

            // Handle image upload if present
            string? imagePath = null;
            if (model.ImageFile != null)
            {
                var folderPath = Path.Combine("wwwroot", "images", "books");
                Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}_{model.ImageFile.FileName}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                imagePath = $"/images/books/{fileName}";
            }
            // Create new Book entity
            var book = new Book
            {
                Title = model.Title,
                Description = model.Description,
                Genre = model.Genre,
                Price = model.Price,
                Stock = model.Stock,
                CoverImage = imagePath,
                WriterId = writer.WriterId
            };
            writer.TotalBooks++;
            await _bookRepo.addAsync(book);
            await _writerRepo.updateAsync(writer);
            return true;

        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _bookRepo.findAsync(id);

            if (book == null)
                return false; // not found

            // Optionally: delete image file if stored locally
            if (!string.IsNullOrEmpty(book.CoverImage))
            {
                var filePath = Path.Combine("wwwroot", book.CoverImage.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            await _bookRepo.removeAsync(book);
            return true;
        }

        public async Task<List<BookDto>> GetAllBookAsync(string? search)
        {
           var books=await _bookRepo.SearchAsync(search);
            return books.Select(b => new BookDto
            {
                BookId = b.BookId,
                Title = b.Title,
                Description = b.Description,
                Price = b.Price,
                Genre = b.Genre,
                CoverImage = b.CoverImage,
                Stock = b.Stock,
                WriterName = b.Writer?.User.FullName,


            }).ToList();
        }

        public async Task<BookDto> UpdateBookAsync(int id, CreateOrUpdateBookDto model)
        {
            var book = await _bookRepo.findAsync(id);
            if (book == null)
                throw new Exception("Book not found");

            book.Title = model.Title ?? book.Title;
            book.Description = model.Description ?? book.Description;
            book.Price = model.Price;   // make Price nullable: decimal?
            book.Genre = model.Genre ?? book.Genre;
            book.Stock = model.Stock;  // make Stock nullable: int?

            // ✅ Handle image upload
            if (model.ImageFile != null)
            {
                var folderPath = Path.Combine("wwwroot", "images", "books");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var uniqueFileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                var filePath = Path.Combine(folderPath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(book.CoverImage))
                {
                    var oldfilePath = Path.Combine("wwwroot", book.CoverImage.TrimStart('/'));
                    if (File.Exists(oldfilePath) && oldfilePath!= filePath)
                    {
                        File.Delete(oldfilePath);
                    }
                }
                book.CoverImage = "/images/books/" + uniqueFileName;
            }

            // ✅ Save update
            await _bookRepo.updateAsync(book);

            // ✅ Always return BookDto
            var writerName = await _bookRepo.GetWriterName(book.WriterId);

            return new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Description = book.Description,
                Price = book.Price,
                Genre = book.Genre,
                CoverImage = book.CoverImage,
                Stock = book.Stock,
                WriterName = writerName
            };
        }

    }
}
