using AgentPro_backend.Club.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Club.Commands;

public static class GetAllClubs
{
    public record Query() : IRequest<List<ClubOutputModel>>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Query, List<ClubOutputModel>>
    {
        public async Task<List<ClubOutputModel>> Handle(Query request, CancellationToken cancellationToken)
        {
            var clubs = await dbContext.Clubs.ToListAsync(cancellationToken: cancellationToken);
            
            return mapper.Map<List<ClubOutputModel>>(clubs);
        }
    }
}