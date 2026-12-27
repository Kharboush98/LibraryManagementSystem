using AutoMapper;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapPlan();
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanDto>();
            CreateMap<PlanDto, Plan>();
        }
    }
}
