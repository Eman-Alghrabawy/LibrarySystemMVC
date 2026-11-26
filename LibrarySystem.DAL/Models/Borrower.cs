using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibrarySystem.DAL.Models
{
    public class Borrower : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required, Guys!")]
        public string Name { get; set; }
        public DateTime MembershipDate { get; set; }

        // Navigational Property (Many) - through Loan
        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
