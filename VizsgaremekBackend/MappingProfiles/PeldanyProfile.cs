using AutoMapper;
using VizsgaremekBackend.Models;
using VizsgaremekBackend.Dtos;

namespace VizsgaremekBackend.MappingProfiles;

public class PeldanyProfile : Profile
{
    public PeldanyProfile()
    {
        CreateMap<Peldany, PeldanyReadDto>().ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type.Name));
        CreateMap<PeldanyReadDto, Peldany>();

        CreateMap<PeldanyWriteDto, Peldany>();
        CreateMap<Peldany, PeldanyWriteDto>();
    }
}