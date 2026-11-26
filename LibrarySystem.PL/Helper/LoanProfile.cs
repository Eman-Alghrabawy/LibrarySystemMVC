using AutoMapper;
using LibrarySystem.PL.ViewModels;

namespace LibrarySystem.PL.Helper
{
    public class LoanProfile : Profile
    {
        public LoanProfile()
        {
            CreateMap<Loan, LoanViewModel>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
                .ForMember(dest => dest.BorrowerName, opt => opt.MapFrom(src => src.Borrower.Name))
                .ReverseMap()
                .ForMember(dest => dest.Book, opt => opt.Ignore())
                .ForMember(dest => dest.Borrower, opt => opt.Ignore());
        }
    }
}
