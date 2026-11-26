using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibrarySystem.DAL.Models
{
    public class Author : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required, Guys!")]
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }

        // Navigational Property (Many)
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
