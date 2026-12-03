using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;

namespace AgentPro_backend.Player.Commands;

public static class AddPlayer
{
    public record Command(PlayerInputModel PlayerInputModel) : IRequest<PlayerOutputModel>;

    public class Handler(AgentProDbContext dbContext, IMapper mapper) : IRequestHandler<Command, PlayerOutputModel>
    {
        public async Task<PlayerOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var player = mapper.Map<AgentPro.Domain.Entities.Player>(request.PlayerInputModel);
            await dbContext.Players.AddAsync(player, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<PlayerOutputModel>(player);
        }
    }
}