using AgentPro_backend.Club.Contracts;
using AutoMapper;
using FootballApi.FbaTeam.Contracts;

namespace AgentPro_backend.Club.Mappers;

public class ClubMapper : Profile
{
    public ClubMapper()
    {
        CreateMap<AgentPro.Domain.Entities.Club, ClubOutputModel>();
        CreateMap<ClubInputModel, AgentPro.Domain.Entities.Club>();
        
        CreateMap<FbaTeamOutputModel, AgentPro.Domain.Entities.Club>()
            .ForMember(dest => dest.Id,
                opt => opt.Ignore())
            .ForMember(dest => dest.ExternalId,
                opt => opt.MapFrom(src => src.Team!.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Team!.Name))
            .ForMember(dest => dest.Country,
                opt => opt.MapFrom(src => src.Team!.Country))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => src.Venue!.Address))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Venue!.City))
            .ForMember(dest => dest.StadiumName,
                opt => opt.MapFrom(src => src.Venue!.Name));
    }
}