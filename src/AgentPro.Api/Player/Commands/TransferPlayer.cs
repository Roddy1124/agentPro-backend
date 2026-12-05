using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Commands;

public static class TransferPlayer
{
    public record Command(string Id, string ClubId): IRequest<PlayerOutputModel>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Command, PlayerOutputModel>
    {
        public async Task<PlayerOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var player = await dbContext.Players
                .Include(c => c.Club)
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (player == null)
                throw new KeyNotFoundException("Player not found");
            
            var club = await dbContext.Clubs
                .FirstOrDefaultAsync(c => c.Id == request.ClubId, cancellationToken);

            if (club == null)
                throw new KeyNotFoundException("Club not found");
            
            player.TransferPlayer(request.ClubId);
          
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<PlayerOutputModel>(player);
        }
    }
}