using AgentPro_backend.Club.Contracts;
using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Queries;

public static class GetAllPlayers
{
    public record Query() : IRequest<List<PlayerOutputModel>>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Query, List<PlayerOutputModel>>
    {
        public async Task<List<PlayerOutputModel>> Handle(Query request, CancellationToken cancellationToken)
        {
            var players = await dbContext.Players
                .Include(p => p.Club)
                .ToListAsync(cancellationToken: cancellationToken);
            
            if (players == null)
                throw new KeyNotFoundException("Players not found");
            
            return mapper.Map<List<PlayerOutputModel>>(players);
        }
    }
}