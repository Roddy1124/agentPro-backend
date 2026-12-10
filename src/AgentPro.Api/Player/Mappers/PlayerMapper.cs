using AgentPro_backend.Player.Contracts;
using AgentPro.Domain.Enums;
using AutoMapper;
using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaPlayerProfile.Models;

namespace AgentPro_backend.Player.Mappers
{
    public class PlayerMapper : Profile
    {
        public PlayerMapper()
        {
             
            CreateMap<PlayerInputModel, AgentPro.Domain.Entities.Player>();
            
            CreateMap<AgentPro.Domain.Entities.Player, UpdatePlayerOutputModel>();
            
            CreateMap<UpdatePlayerInputModel, AgentPro.Domain.Entities.Player>();
            
            CreateMap<AgentPro.Domain.Entities.Player, GetPlayerByIdOutputModel>()
                .ForMember(dest => dest.CurrentClubName, opt => opt.MapFrom(src => src.Club.Name));

            
            CreateMap<AgentPro.Domain.Entities.Player, PlayerOutputModel>()
                .ForMember(dest => dest.CurrentClubName, 
                    opt => opt.MapFrom(src => src.Club.Name))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src =>
                    src.BirthDate.HasValue 
                        ? DateTime.Today.Year - src.BirthDate.Value.Year -
                                             (DateTime.Today < src.BirthDate.Value.ToDateTime(TimeOnly.MinValue) ? 1 : 0)
                        : (int?)null
                ));
            
            CreateMap<FbaPlayerProfileModel, AgentPro.Domain.Entities.Player>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForCtorParam("birthDate", opt =>
                    opt.MapFrom(src => ParseBirthDate(src.Birth!.Date)))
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
        
        private static DateOnly? ParseBirthDate(string? birthDate)
        {
            if (string.IsNullOrWhiteSpace(birthDate))
                return null;

            return DateOnly.TryParse(birthDate, out var date)
                ? date
                : null;
        }
    }
}