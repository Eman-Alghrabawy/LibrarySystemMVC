using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.PL.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }
        [Required]
        [StringLength(maximumLength: 100, MinimumLength = 2)]
        public string Title { get; set; }
        [Required]
        public string ISBN { get; set; }
        public Author? Author { get; set; }
        [Required(ErrorMessage = "Please select an Author")]
        public int? AuthorId { get; set; }
    }
}
