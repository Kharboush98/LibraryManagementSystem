using AutoMapper;
<<<<<<< HEAD
using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.DTOs.Plan;

=======
using LibraryManagementSystem.DTOs;
>>>>>>> Dev
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapAuthor();
            MapPlan();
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
    }
}
