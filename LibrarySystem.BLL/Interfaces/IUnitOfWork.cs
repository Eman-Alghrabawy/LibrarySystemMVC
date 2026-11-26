using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        IAuthorRepository Authors { get; }
        IBookRepository Books { get; }
        IBorrowerRepository Borrowers { get; }
        ILoanRepository Loans { get; }
        Task<int> SaveChangesAsync();
    }
}
