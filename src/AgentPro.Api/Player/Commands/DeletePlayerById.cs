using AgentPro.Infrastructure.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Commands;

public static class DeletePlayerById
{
    public record Command(string Id) : IRequest<Unit>;

    public class Handler(AgentProDbContext dbContext)
        : IRequestHandler<Command, Unit>
    {
        public async Task<Unit> Handle(Command request, CancellationToken cancellationToken)
        {
            var player = await dbContext.Players
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (player == null)
                throw new KeyNotFoundException("Player not found");

            dbContext.Players.Remove(player);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}