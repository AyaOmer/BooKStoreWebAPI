using BookStoreWebApi.DTO.Book;
using BookStoreWebApi.Services;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookStoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookServices _bookServices;

        public BookController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }
        [HttpGet("GetBookById/{id}")]
        public async Task<ActionResult<BookDto>> GetBookById(int id)
        {
            var book = await _bookServices.GetBookByIdAsync(id);
            if (book == null)
                return NotFound($"Book with ID {id} not found.");

            return Ok(book);
        }
        [HttpPost("createBook")]
        public async Task<IActionResult> createBook([FromForm]CreateOrUpdateBookDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.FindFirstValue("uid");
            if (userId == null)
                return Unauthorized("User not authenticated.");

            try
            {
                await _bookServices.AddBookAsync(userId, model);
                return Ok(new { message = "Book created successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("GetAllBooks")]
      
        public async Task<ActionResult<List<BookDto>>> GetAllBooks([FromQuery] string? search)
        {
            var books = await _bookServices.GetAllBookAsync(search);

            if (books == null || !books.Any())
                return NotFound("No books found.");

            return Ok(books);
        }

        [HttpPut("UpdateBook/{id}")]
        public async Task<ActionResult<BookDto>> UpdateBook(int id, [FromForm] CreateOrUpdateBookDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedBook = await _bookServices.UpdateBookAsync(id, model);
            if (updatedBook == null)
                return NotFound($"Book with ID {id} not found.");

            return Ok(updatedBook);
        }
        [HttpDelete("DeleteBook/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var deleted = await _bookServices.DeleteBookAsync(id);

            if (!deleted)
                return NotFound($"Book with ID {id} not found.");

            return Ok(new { Message = "Book deleted successfully." });
        }

    }
}
