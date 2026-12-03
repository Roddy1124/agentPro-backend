using AgentPro_backend.PlayerContract.Contracts;
using AutoMapper;

namespace AgentPro_backend.PlayerContract.Mappers;

public class PlayerContractMapper : Profile
{
    public PlayerContractMapper()
    {
        CreateMap<AgentPro.Domain.Entities.PlayerContract, PlayerContractOutputModel>();
    }
}