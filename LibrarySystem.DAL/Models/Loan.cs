using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.DAL.Models
{
    // Loan is the Join Entity for the Many-to-Many between Book and Borrower.
    // It does NOT inherit from BaseEntity because it has no Id of its own:
    // its Primary Key is the composite (BookId + BorrowerId).
    public class Loan
    {
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int BorrowerId { get; set; }
        public Borrower Borrower { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
