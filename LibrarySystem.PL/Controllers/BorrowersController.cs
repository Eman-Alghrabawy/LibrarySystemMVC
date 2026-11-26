using LibrarySystem.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.PL.Controllers
{
    public class BorrowersController : Controller
    {
        private const int PageSize = 10;
        private readonly IBorrowerService _borrowerService;

        public BorrowersController(IBorrowerService borrowerService)
            => _borrowerService = borrowerService;

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1) // Get All
        {
            var result = await _borrowerService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data); // Model Binding
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Borrower borrower)
        {
            if (!ModelState.IsValid)
                return View(borrower);

            var result = await _borrowerService.CreateAsync(borrower);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(borrower);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await BorrowersControllerHandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await BorrowersControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Borrower borrower)
        {
            if (id != borrower.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _borrowerService.UpdateAsync(borrower);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(borrower);
        }

        public async Task<IActionResult> Delete(int? id)
            => await BorrowersControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName(nameof(Delete))]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _borrowerService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> BorrowersControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _borrowerService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
