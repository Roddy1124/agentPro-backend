using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Queries;

public static class GetPlayerById
{
    public record Query(string Id) : IRequest<GetPlayerByIdOutputModel>;

    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Query, GetPlayerByIdOutputModel>
    {
        public async Task<GetPlayerByIdOutputModel> Handle(Query request, CancellationToken cancellationToken)
        {
            var player = await dbContext.Players
                .Include(c => c.Club)
                .Include(p => p.Stats)
                .Include(p => p.Contracts)
                .FirstOrDefaultAsync(
                    p => p.Id == request.Id,
                    cancellationToken
                );
            
            if (player == null)
                return null!;
            
            return mapper.Map<GetPlayerByIdOutputModel>(player);
        }
    }
}
