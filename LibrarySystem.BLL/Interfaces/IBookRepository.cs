using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Interfaces
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<IEnumerable<Book>> GetAllAsync(string title);
        Task<IEnumerable<Book>> GetAllWithAuthorAsync();
    }
}
