using AgentPro_backend.Player.Contracts;
using AgentPro.Domain.Enums;
using AutoMapper;
using FootballApi.FbaPlayerProfile.Contracts;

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
                .ForCtorParam("firstName", opt =>
                    opt.MapFrom(src => src.Response![0].Player!.Firstname))
                .ForCtorParam("lastName", opt =>
                    opt.MapFrom(src => src.Response![0].Player!.Lastname))
                .ForCtorParam("height", opt =>
                    opt.MapFrom(src => src.Response![0].Player!.Height))
                .ForCtorParam("weight", opt =>
                    opt.MapFrom(src => src.Response![0].Player!.Weight))
                .ForCtorParam("preferredFoot", opt =>
                    opt.MapFrom(src => (PreferredFoot?)null))
                .ForCtorParam("nationality", opt =>
                    opt.MapFrom(src => src.Response![0].Player!.Nationality))
                .ForCtorParam("transferValue", opt =>
                    opt.MapFrom(src => (int?)null))
                .ForCtorParam("position", opt =>
                    opt.MapFrom(src => (PlayerPosition?)null))
                .ForCtorParam("externalId", opt =>
                    opt.MapFrom(src => (int?)src.Response![0].Player!.Id));
        }
    }
}