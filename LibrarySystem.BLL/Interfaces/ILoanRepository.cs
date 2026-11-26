using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Interfaces
{
    // Loan does not use IGenericRepository: it has a composite key, not an int Id.
    public interface ILoanRepository
    {
        Task CreateAsync(Loan loan);
        void Update(Loan loan);
        void Delete(Loan loan);
        Task<Loan?> GetAsync(int bookId, int borrowerId);
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<IEnumerable<Loan>> GetAllAsync(string searchValue);
    }
}
