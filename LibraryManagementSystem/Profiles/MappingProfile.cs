using AutoMapper;
using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapAuthor();
        }

        private void MapAuthor()
        {
            CreateMap<Authors, AuthorDto>();
            CreateMap<CreateAuthorDto, Authors>();
            CreateMap<UpdateAuthorDto, Authors>();
        }
    }
}
