using BookStoreWebApi.DataBase;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BookStoreWebApi.Services.implementation
{
    public class Repositry<T> : IRepositry<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbset;

        public Repositry(AppDbContext context)
        {
            _context = context;
            _dbset = _context.Set<T>();
        }



        public async Task addAsync(T entity)
        {
            await _dbset.AddAsync(entity);
            await SaveAsync();
        }

        public async Task<T> findAsync(object id)
        {
            return await _dbset.FindAsync(id);

        }

        public async Task<Writer> FindWriterAsync(string userId)
        {
            var writer =  await _context.Writers.FirstOrDefaultAsync(w => w.UserId == userId);
            return writer;

        }

        public async  Task<List<T>>? getAllAsync()
        {
            return await _dbset.ToListAsync();
        }

        public async Task removeAsync(T entity)
        {

            _dbset.Remove(entity);
            await SaveAsync();
        }

        public async Task SaveAsync()
        {
          
            await _context.SaveChangesAsync();

        }

        public async Task<List<Book>> SearchAsync(string search)
        {
            var books = await _context.Books.Include(w => w.Writer).ThenInclude(u => u.User).ToListAsync();
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                books=books.Where(b=>
                b.Title.ToLower().Contains(search) || 
                b.Genre!=null&&b.Genre.ToLower().Contains(search)||
                b.Writer!=null&& b.Writer.User.FullName.ToLower().Contains(search)).ToList();
            }
            return books;

        }

        public async Task updateAsync(T entity)
        {
            _dbset.Update(entity);
            await SaveAsync();
        }
        public async Task<string> ?GetWriterName(int id)
        {
            var writer = await _context.Writers
            .Include(w => w.User)
           .FirstOrDefaultAsync(w => w.WriterId == id);
            if (writer == null)
                return null;
            return writer.User.FullName;
        }
    }
}
