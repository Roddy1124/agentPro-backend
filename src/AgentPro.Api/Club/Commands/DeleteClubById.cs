using AgentPro.Infrastructure.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Club.Commands;

public static class DeleteClubById
{
    public record Command(string Id) : IRequest<Unit>;

    public class Handler(AgentProDbContext dbContext) : IRequestHandler<Command, Unit>
    {
        public async Task<Unit> Handle(Command request, CancellationToken cancellationToken)
        {
            var club = await dbContext.Clubs
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (club == null)
                throw new KeyNotFoundException("Club not found");

            dbContext.Clubs.Remove(club);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}