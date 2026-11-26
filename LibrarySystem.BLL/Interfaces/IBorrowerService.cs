using LibrarySystem.BLL.Models;
using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Interfaces
{
    public interface IBorrowerService
    {
        Task<Result<PaginatedList<Borrower>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<Borrower>> GetByIdAsync(int id);
        Task<Result<Borrower>> CreateAsync(Borrower borrower);
        Task<Result<Borrower>> UpdateAsync(Borrower borrower);
        Task<Result<Borrower>> DeleteAsync(int id);
    }
}
