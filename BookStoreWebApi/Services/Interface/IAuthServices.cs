using BookStoreWebApi.DTO;
using BookStoreWebApi.Models;

namespace BookStoreWebApi.Services.Interface
{
    public interface IAuthServices
    {
        Task<AuthModel> RegisterAsync(RegisterDto model);
        Task<AuthModel> GetTokenAsync(TokenRequestDto model);
        Task<string> AddRoleAsync(AddRoleDto model);
    }
}
