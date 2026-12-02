using AgentPro_backend.PlayerStats.Contracts;
using AutoMapper;

namespace AgentPro_backend.PlayerStats.Mappers;

public class PlayerStatsMapper : Profile
{
    public PlayerStatsMapper()
    {
        CreateMap<AgentPro.Domain.Entities.PlayerStats, PlayerStatsOutputModel>();
    }
    
}