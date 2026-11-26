using LibrarySystem.BLL.Interfaces;
using LibrarySystem.DAL.Data;
using LibrarySystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Implementations
{
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDbContext _dbContext;
        protected DbSet<Loan> _dbSet;

        public LoanRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<Loan>();
        }

        public async Task CreateAsync(Loan loan)
            => await _dbSet.AddAsync(loan);

        public void Update(Loan loan)
            => _dbSet.Update(loan);

        public void Delete(Loan loan)
            => _dbSet.Remove(loan);

        public async Task<Loan?> GetAsync(int bookId, int borrowerId)
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .FirstOrDefaultAsync(l => l.BookId == bookId && l.BorrowerId == borrowerId);

        public async Task<IEnumerable<Loan>> GetAllAsync()
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .ToListAsync();

        public async Task<IEnumerable<Loan>> GetAllAsync(string searchValue)
            => await _dbSet.Include(l => l.Book)
                           .Include(l => l.Borrower)
                           .Where(l => l.Book.Title.ToLower().Contains(searchValue.ToLower())
                                    || l.Borrower.Name.ToLower().Contains(searchValue.ToLower()))
                           .ToListAsync();
    }
}
