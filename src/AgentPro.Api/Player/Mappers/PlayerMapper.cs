using AgentPro_backend.Player.Contracts;
using AutoMapper;

namespace AgentPro_backend.Player.Mappers
{
    public class PlayerMapper : Profile
    {
        public PlayerMapper()
        {
            CreateMap<AgentPro.Domain.Entities.Player, PlayerOutputModel>();
            CreateMap<PlayerInputModel, AgentPro.Domain.Entities.Player>();
            CreateMap<AgentPro.Domain.Entities.Player, GetPlayerByIdOutputModel>();
        }
    }
}