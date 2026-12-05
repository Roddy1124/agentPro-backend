using AgentPro_backend.Club.Contracts;
using AutoMapper;

namespace AgentPro_backend.Club.Mappers;

public class ClubMapper : Profile
{
    public ClubMapper()
    {
        CreateMap<AgentPro.Domain.Entities.Club, ClubOutputModel>();
        CreateMap<ClubInputModel, AgentPro.Domain.Entities.Club>();
    }
}