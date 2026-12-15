using AutoMapper;
using VizsgaremekBackend.Dtos;
using Kolcsonzes = VizsgaremekBackend.Models.Kolcsonzes;

namespace VizsgaremekBackend.MappingProfiles;

public class KolcsonzesProfile : Profile
{
    public KolcsonzesProfile()
    {
        CreateMap<Kolcsonzes, KolcsonzesReadDto>().ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Peldany.Type.Name));
        CreateMap<KolcsonzesReadDto, Kolcsonzes>();

        CreateMap<KolcsonzesWriteDto, Kolcsonzes>();
        CreateMap<Kolcsonzes, KolcsonzesWriteDto>();
    }
}