using AgentPro_backend.Player.Contracts;
using AgentPro.Domain.Enums;
using AutoMapper;
using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaPlayerProfile.ResponseModels;

namespace AgentPro_backend.Player.Mappers
{
    public class PlayerMapper : Profile
    {
        public PlayerMapper()
        {
            CreateMap<AgentPro.Domain.Entities.Player, PlayerOutputModel>();
            CreateMap<PlayerInputModel, AgentPro.Domain.Entities.Player>();
            CreateMap<AgentPro.Domain.Entities.Player, GetPlayerByIdOutputModel>();
            
            CreateMap<FbaPlayerProfileModel, AgentPro.Domain.Entities.Player>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForCtorParam("preferredFoot", opt =>
                    opt.MapFrom(src => (PreferredFoot?)null))
                .ForCtorParam("transferValue", opt =>
                    opt.MapFrom(src => (int?)null))
                .ForCtorParam("position", opt =>
                    opt.MapFrom(src => (PlayerPosition?)null))
                .ForCtorParam("clubId", opt =>
                    opt.MapFrom(src => (string?)null))
                .ForCtorParam("externalId", opt =>
                    opt.MapFrom(src => (int?)src.Id));
        }
    }
}