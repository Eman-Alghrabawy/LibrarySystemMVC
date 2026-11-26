using AutoMapper;
using LibrarySystem.PL.ViewModels;

namespace LibrarySystem.PL.Helper
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<Book, BookViewModel>().ReverseMap();
        }
    }
}
