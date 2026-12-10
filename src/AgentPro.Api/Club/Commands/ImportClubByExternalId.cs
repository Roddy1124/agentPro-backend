using AgentPro_backend.Club.Contracts;
using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using FootballApi.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Club.Commands;

public class ImportClubByExternalId
{
    public record Command(int ExternalId) : IRequest<ClubOutputModel?>;

    public class Handler(
        AgentProDbContext dbContext, IMapper mapper, IFootballApiService footballApiService)
        : IRequestHandler<Command, ClubOutputModel?>
    {
        public async Task<ClubOutputModel?> Handle(
            Command request,
            CancellationToken cancellationToken)
        {
            var existingClub = await dbContext.Clubs
                .FirstOrDefaultAsync(
                    p => p.ExternalId == request.ExternalId,
                    cancellationToken
                );

            if (existingClub != null)
                return mapper.Map<ClubOutputModel>(existingClub);
            
            var apiResponse = await footballApiService
                .GetTeamById(request.ExternalId);

            if (apiResponse?.Response == null ||
                !apiResponse.Response.Any())
                return null;

            var apiClub = apiResponse.Response[0];

            if (apiClub?.Team == null)
                return null;

            var club = mapper.Map<AgentPro.Domain.Entities.Club>(apiClub);

            await dbContext.Clubs.AddAsync(club, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

            return mapper.Map<ClubOutputModel>(club);;
        }
    }
}