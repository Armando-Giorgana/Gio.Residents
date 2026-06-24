using AutoMapper;
using Gio.Residents.Model;
using Gio.Residents.Model.Enums;
using Gio.Residents.Repositories.PostgresSql.Entities;

namespace Gio.Residents.Repositories.PostgresSql.Mappers;

/// <summary>Maps <see cref="ResidentModel"/> ⇄ <see cref="ResidentEntity"/>.</summary>
public sealed class ResidentsMappingProfile : Profile
{
    public ResidentsMappingProfile()
    {
        CreateMap<ResidentEntity, ResidentModel>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (ResidentType)src.TypeId));

        CreateMap<ResidentModel, ResidentEntity>()
            .ForMember(dest => dest.TypeId, opt => opt.MapFrom(src => (short)src.Type));
    }
}
