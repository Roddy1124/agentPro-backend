using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Commands;

public static class UpdatePlayerById
{
    public record Command(string Id, UpdatePlayerInputModel InputModel) : IRequest<UpdatePlayerOutputModel>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Command, UpdatePlayerOutputModel>
    {
        public async Task<UpdatePlayerOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var player = await dbContext.Players
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (player == null)
                throw new KeyNotFoundException("Player not found");
            
            var playerToUpdate = mapper.Map<AgentPro.Domain.Entities.Player>(request.InputModel);
            
            player.UpdatePlayer(playerToUpdate);
          
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<UpdatePlayerOutputModel>(player);
        }
    }
}