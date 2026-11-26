using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.PL.ViewModels
{
    public class LoanViewModel
    {
        [Required(ErrorMessage = "Please select a Book")]
        public int BookId { get; set; }
        [Required(ErrorMessage = "Please select a Borrower")]
        public int BorrowerId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public Book? Book { get; set; }
        public Borrower? Borrower { get; set; }

        // Filled by AutoMapper from Book.Title / Borrower.Name for Details/Delete display
        public string? BookTitle { get; set; }
        public string? BorrowerName { get; set; }
    }
}
