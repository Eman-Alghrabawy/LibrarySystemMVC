using LibrarySystem.BLL.Interfaces;
using LibrarySystem.BLL.Models;
using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Services
{
    public class BorrowerService : IBorrowerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowerService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Borrower>> CreateAsync(Borrower borrower)
        {
            await _unitOfWork.Borrowers.CreateAsync(borrower);
            await _unitOfWork.SaveChangesAsync();
            return Result<Borrower>.Success(borrower);
        }

        public async Task<Result<Borrower>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Borrowers.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Borrower>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var items = await _unitOfWork.Borrowers.GetAllAsync();
            var paginatedList = PaginatedList<Borrower>.Create(items, pageIndex, pageSize);

            return Result<PaginatedList<Borrower>>.Success(paginatedList);
        }

        public async Task<Result<Borrower>> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Borrowers.GetAsync(id);

            return item is null ? Result<Borrower>.Failure("Borrower is not found.") : Result<Borrower>.Success(item);
        }

        public async Task<Result<Borrower>> UpdateAsync(Borrower borrower)
        {
            _unitOfWork.Borrowers.Update(borrower);
            await _unitOfWork.SaveChangesAsync();
            return Result<Borrower>.Success(borrower);
        }
    }
}
