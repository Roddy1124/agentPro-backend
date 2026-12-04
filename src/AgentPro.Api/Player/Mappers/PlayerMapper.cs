using AgentPro_backend.FootballApiService.Contract;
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
            
            CreateMap<FbaPlayerOutputModel, AgentPro.Domain.Entities.Player>()
                .ForMember(dest => dest.ExternalId,
                    opt => opt.MapFrom(src => src.Response[0].Player.Id))
                .ForMember(dest => dest.FirstName,
                    opt => opt.MapFrom(src => src.Response[0].Player.Firstname))
                .ForMember(dest => dest.LastName,
                    opt => opt.MapFrom(src => src.Response[0].Player.Lastname))
                .ForMember(dest => dest.Country,
                    opt => opt.MapFrom(src => src.Response[0].Player.Nationality));
        }
    }
}