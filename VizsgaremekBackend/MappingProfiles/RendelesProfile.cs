using AutoMapper;
using VizsgaremekBackend.Models;
using VizsgaremekBackend.Dtos;

namespace VizsgaremekBackend.MappingProfiles;

public class RendelesProfile : Profile
{
    public RendelesProfile()
    {
        CreateMap<Rendeles, RendelesReadDto>().ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type.Name));
        CreateMap<RendelesReadDto, Rendeles>();
        
        CreateMap<RendelesWriteDto, Rendeles>();
        CreateMap<Rendeles, RendelesWriteDto>();
    }
}