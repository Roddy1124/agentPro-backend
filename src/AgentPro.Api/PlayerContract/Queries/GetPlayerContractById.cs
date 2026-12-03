using AgentPro_backend.Player.Contracts;
using AgentPro_backend.PlayerContract.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.PlayerContract.Queries;

public static class GetPlayerContractById
{
    public record Query(string Id) : IRequest<PlayerContractOutputModel>;

    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Query, PlayerContractOutputModel>
    {
        public async Task<PlayerContractOutputModel> Handle(Query request, CancellationToken cancellationToken)
        {
            var contract = await dbContext.PlayerContracts
                .FirstOrDefaultAsync(
                    c => c.Id == request.Id,
                    cancellationToken
                );
            
            if (contract == null)
                return null!;
            
            return mapper.Map<PlayerContractOutputModel>(contract);
        }
    }
}