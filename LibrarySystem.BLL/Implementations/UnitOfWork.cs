using LibrarySystem.BLL.Interfaces;
using LibrarySystem.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Lazy<IAuthorRepository> _authorRepository;
        private readonly Lazy<IBookRepository> _bookRepository;
        private readonly Lazy<IBorrowerRepository> _borrowerRepository;
        private readonly Lazy<ILoanRepository> _loanRepository;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_dbContext));
            _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_dbContext));
            _borrowerRepository = new Lazy<IBorrowerRepository>(() => new BorrowerRepository(_dbContext));
            _loanRepository = new Lazy<ILoanRepository>(() => new LoanRepository(_dbContext));
        }

        public IAuthorRepository Authors => _authorRepository.Value;
        public IBookRepository Books => _bookRepository.Value;
        public IBorrowerRepository Borrowers => _borrowerRepository.Value;
        public ILoanRepository Loans => _loanRepository.Value;

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
}
