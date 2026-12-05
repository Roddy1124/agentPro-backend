using AgentPro_backend.Club.Contracts;
using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Club.Commands;

public class UpdateClubById
{
    public record Command(string Id, ClubInputModel InputModel) : IRequest<ClubOutputModel>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Command, ClubOutputModel>
    {
        public async Task<ClubOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var club = await dbContext.Clubs
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
            
            if (club == null)
                throw new KeyNotFoundException("Club not found");
            
            var clubToUpdate = mapper.Map<AgentPro.Domain.Entities.Club>(request.InputModel);
            
            club.UpdateClub(clubToUpdate);
            
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<ClubOutputModel>(club);
        }
    }
}