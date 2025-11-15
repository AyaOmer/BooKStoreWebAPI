using BookStoreWebApi.Models;

namespace BookStoreWebApi.Services.Interface
{
    public interface IRepositry<T> where T:class
    {
        Task addAsync(T entity);
        Task updateAsync(T entity);
        Task removeAsync(T entity);
        Task<T> findAsync(object id);
        Task<List<T>>? getAllAsync();
        Task SaveAsync();
        Task<Writer> FindWriterAsync(string userId);
        Task<List<Book>> SearchAsync(string search);
        Task<string> GetWriterName(int id);


    }
}
