using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibrarySystem.DAL.Models
{
    public class Book : BaseEntity
    {
        [Required(ErrorMessage = "Title is Required, Guys!")]
        public string Title { get; set; }
        [Required(ErrorMessage = "ISBN is Required, Guys!")]
        public string ISBN { get; set; }

        // Navigational Property (One)
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        // Navigational Property (Many) - through Loan
        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
