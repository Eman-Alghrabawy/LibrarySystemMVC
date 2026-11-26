using AutoMapper;
using LibrarySystem.BLL.Interfaces;
using LibrarySystem.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.PL.Controllers
{
    // A Loan is identified by (BookId + BorrowerId) together, so every
    // Details / Edit / Delete action takes both ids, not a single id.
    public class LoansController : Controller
    {
        private const int PageSize = 10;
        private readonly ILoanService _loanService;
        private readonly IMapper _mapper;
        private readonly IBookService _bookService;
        private readonly IBorrowerService _borrowerService;

        public LoansController(ILoanService loanService, IMapper mapper, IBookService bookService, IBorrowerService borrowerService)
        {
            _loanService = loanService;
            _mapper = mapper;
            _bookService = bookService;
            _borrowerService = borrowerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _loanService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            var loans = _mapper.Map<IEnumerable<LoanViewModel>>(result.Data);

            var model = PaginatedList<LoanViewModel>.Create(
                loans,
                result.Data.TotalCount,
                result.Data.PageIndex,
                PageSize
                );

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadBooksAndBorrowersAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoanViewModel loanVM)
        {
            if (!ModelState.IsValid)
            {
                await LoadBooksAndBorrowersAsync();
                return View(loanVM);
            }

            var loan = _mapper.Map<LoanViewModel, Loan>(loanVM);

            var result = await _loanService.CreateAsync(loan);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await LoadBooksAndBorrowersAsync();
                return View(loanVM);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? bookId, int? borrowerId) => await LoanControllerHandlerAsync(bookId, borrowerId, nameof(Details));
        public async Task<IActionResult> Edit(int? bookId, int? borrowerId) => await LoanControllerHandlerAsync(bookId, borrowerId, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit(int bookId, int borrowerId, LoanViewModel loanVM)
        {
            if (bookId != loanVM.BookId || borrowerId != loanVM.BorrowerId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var loan = _mapper.Map<Loan>(loanVM);

                var result = await _loanService.UpdateAsync(loan);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(loanVM);
        }

        public async Task<IActionResult> Delete(int? bookId, int? borrowerId) => await LoanControllerHandlerAsync(bookId, borrowerId, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? bookId, int? borrowerId)
        {
            if (!bookId.HasValue || !borrowerId.HasValue)
                return BadRequest();

            var result = await _loanService.DeleteAsync(bookId.Value, borrowerId.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> LoanControllerHandlerAsync(int? bookId, int? borrowerId, string viewName)
        {
            if (!bookId.HasValue || !borrowerId.HasValue)
                return BadRequest();

            var result = await _loanService.GetByIdAsync(bookId.Value, borrowerId.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var loanVM = _mapper.Map<LoanViewModel>(result.Data);

            return View(viewName, loanVM);
        }

        private async Task LoadBooksAndBorrowersAsync()
        {
            var books = (await _bookService.GetAllAsync(null, 1, int.MaxValue)).Data
                ?? PaginatedList<Book>.Create(Enumerable.Empty<Book>(), 1, 1);
            ViewBag.Books = new SelectList(books, "Id", "Title");

            var borrowers = (await _borrowerService.GetAllAsync(1, int.MaxValue)).Data
                ?? PaginatedList<Borrower>.Create(Enumerable.Empty<Borrower>(), 1, 1);
            ViewBag.Borrowers = new SelectList(borrowers, "Id", "Name");
        }
    }
}
