using BookStoreWebApi.DTO.Book;
using BookStoreWebApi.Models;

namespace BookStoreWebApi.Services.Interface
{
    public interface IBookServices
    {
         Task<bool> AddBookAsync(string userId, CreateOrUpdateBookDto model);
        Task<List<BookDto>> GetAllBookAsync(string? search);
        Task<BookDto> UpdateBookAsync(int id, CreateOrUpdateBookDto model);
        Task<BookDto?> GetBookByIdAsync(int id);

        Task<bool> DeleteBookAsync(int id);



    }
}
