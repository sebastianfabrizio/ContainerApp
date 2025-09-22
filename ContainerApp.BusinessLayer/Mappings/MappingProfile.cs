using ContainerApp.DTOs;
using ContainerApp.Entities;
using AutoMapper;
namespace ContainerApp.BusinessLayer.Mappings
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Container, ContainerListDto>();
            CreateMap<Container, ContainerDetailsDto>();
            CreateMap<Container, ContainerCreateDto>().ReverseMap();
            CreateMap<Container, ContainerEditDto>().ReverseMap();
        }

    }
}
