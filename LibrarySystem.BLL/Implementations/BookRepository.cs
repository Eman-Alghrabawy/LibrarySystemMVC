using LibrarySystem.BLL.Interfaces;
using LibrarySystem.DAL.Data;
using LibrarySystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Book>> GetAllAsync(string title)
            => await _dbSet.Include(b => b.Author)
                            .Where(b => b.Title.ToLower().Contains(title.ToLower()))
                            .ToListAsync();

        // FIX (from the MVC Demo): the no-search GetAll now Includes the Author too,
        // so the Author column in Index is never empty.
        public async Task<IEnumerable<Book>> GetAllWithAuthorAsync()
            => await _dbSet.Include(b => b.Author).ToListAsync();
    }
}
