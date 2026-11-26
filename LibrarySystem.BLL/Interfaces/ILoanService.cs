using LibrarySystem.BLL.Models;
using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Interfaces
{
    // Loan is identified by its composite key (BookId + BorrowerId), not a single Id.
    public interface ILoanService
    {
        Task<Result<PaginatedList<Loan>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize);
        Task<Result<Loan>> GetByIdAsync(int bookId, int borrowerId);
        Task<Result<Loan>> CreateAsync(Loan loan);
        Task<Result<Loan>> UpdateAsync(Loan loan);
        Task<Result<Loan>> DeleteAsync(int bookId, int borrowerId);
    }
}
