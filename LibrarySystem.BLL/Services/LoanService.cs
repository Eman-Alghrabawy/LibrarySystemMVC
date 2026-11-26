using LibrarySystem.BLL.Interfaces;
using LibrarySystem.BLL.Models;
using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Services
{
    public class LoanService : ILoanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoanService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Loan>> CreateAsync(Loan loan)
        {
            if (loan.ReturnDate.HasValue && loan.ReturnDate.Value < loan.LoanDate)
                return Result<Loan>.Failure("Return Date cannot be before Loan Date.");

            var existing = await _unitOfWork.Loans.GetAsync(loan.BookId, loan.BorrowerId);
            if (existing is not null)
                return Result<Loan>.Failure("This Book is already loaned to this Borrower.");

            await _unitOfWork.Loans.CreateAsync(loan);
            await _unitOfWork.SaveChangesAsync();
            return Result<Loan>.Success(loan);
        }

        public async Task<Result<Loan>> DeleteAsync(int bookId, int borrowerId)
        {
            var result = await GetByIdAsync(bookId, borrowerId);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Loans.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Loan>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var loans = string.IsNullOrWhiteSpace(searchValue)
                            ? await _unitOfWork.Loans.GetAllAsync()
                            : await _unitOfWork.Loans.GetAllAsync(searchValue);

            var paginatedList = PaginatedList<Loan>.Create(loans, pageIndex, pageSize);
            return Result<PaginatedList<Loan>>.Success(paginatedList);
        }

        public async Task<Result<Loan>> GetByIdAsync(int bookId, int borrowerId)
        {
            var loan = await _unitOfWork.Loans.GetAsync(bookId, borrowerId);
            return loan is null ? Result<Loan>.Failure("Loan is not found.") : Result<Loan>.Success(loan);
        }

        public async Task<Result<Loan>> UpdateAsync(Loan loan)
        {
            if (loan.ReturnDate.HasValue && loan.ReturnDate.Value < loan.LoanDate)
                return Result<Loan>.Failure("Return Date cannot be before Loan Date.");

            _unitOfWork.Loans.Update(loan);
            await _unitOfWork.SaveChangesAsync();
            return Result<Loan>.Success(loan);
        }
    }
}
