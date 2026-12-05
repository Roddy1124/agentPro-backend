using AgentPro_backend.Club.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;

namespace AgentPro_backend.Club.Commands;

public static class AddClub
{
    public record Command(ClubInputModel InputModel) : IRequest<ClubOutputModel>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper) : IRequestHandler<Command, ClubOutputModel>
    {
        public async Task<ClubOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var club = mapper.Map<AgentPro.Domain.Entities.Club>(request.InputModel);
            await dbContext.AddAsync(club, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<ClubOutputModel>(club);
        }
    }
}