using AgentPro_backend.Contract.Contracts;
using AutoMapper;

namespace AgentPro_backend.Contract.Mappers;

public class ContractMapper : Profile
{
    public ContractMapper()
    {
        CreateMap<AgentPro.Domain.Entities.Contract, ContractOutputModel>();
    }
}