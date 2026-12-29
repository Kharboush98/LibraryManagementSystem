using AutoMapper;
using LibraryManagementSystem.DTOs.Author;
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
    }
}
