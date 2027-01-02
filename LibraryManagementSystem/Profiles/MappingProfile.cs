using AutoMapper;
using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.DTOs.Book;
using LibraryManagementSystem.DTOs.Category;
using LibraryManagementSystem.DTOs.Plan;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapAuthor();
            MapPlan();
            MapCategory();
            MapBook();
        }

        private void MapAuthor()
        {
            CreateMap<Authors, AuthorDto>();
            CreateMap<CreateAuthorDto, Authors>();
            CreateMap<UpdateAuthorDto, Authors>();
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanDto>();
            CreateMap<PlanDto, Plan>();
        }

        private void MapCategory()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ParentCategoryName, opt => opt.MapFrom(src => src.ParentCategory != null ? src.ParentCategory.Name : null))
                .ForMember(dest => dest.BookCount, opt => opt.MapFrom(src => src.Books != null ? src.Books.Count : 0));

            CreateMap<Category, SubCategoryDto>();

            CreateMap<CreateCategoryDto, Category>();
        }

        private void MapBook()
        {
            CreateMap<Authors, AuthorSummaryDto>();
            CreateMap<Category, CategorySummaryDto>();

            CreateMap<Book, BookDto>();
            
            CreateMap<CreateBookDto, Book>()
                .ForMember(dest => dest.Authors, opt => opt.Ignore())
                .ForMember(dest => dest.Categories, opt => opt.Ignore());

            CreateMap<UpdateBookDto, Book>()
                .ForMember(dest => dest.Authors, opt => opt.Ignore())
                .ForMember(dest => dest.Categories, opt => opt.Ignore())
                .ForMember(dest => dest.AvailableCopies, opt => opt.Ignore());
        }
    }
}
