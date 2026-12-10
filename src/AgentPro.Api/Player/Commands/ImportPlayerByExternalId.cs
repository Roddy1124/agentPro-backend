using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using FootballApi.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Commands;

public static class ImportPlayerByExternalId
{
    public record Command(int ExternalId) : IRequest<PlayerOutputModel?>;

    public class Handler(
        AgentProDbContext dbContext, IMapper mapper, IFootballApiService footballApiService)
        : IRequestHandler<Command, PlayerOutputModel?>
    {
        public async Task<PlayerOutputModel?> Handle(
            Command request,
            CancellationToken cancellationToken)
        {
            var existingPlayer = await dbContext.Players
                .FirstOrDefaultAsync(
                    p => p.ExternalId == request.ExternalId,
                    cancellationToken
                );

            if (existingPlayer != null)
                return mapper.Map<PlayerOutputModel>(existingPlayer);
            
            var apiResponse = await footballApiService
                .GetPlayerById(request.ExternalId);

            if (apiResponse?.Response == null ||
                !apiResponse.Response.Any())
                return null;
            
            var apiPlayer = apiResponse.Response[0].Player;

            if (apiPlayer == null)
                throw new KeyNotFoundException("Players not found");

            var player = mapper.Map<AgentPro.Domain.Entities.Player>(apiPlayer);
            
            await dbContext.Players.AddAsync(
                player,
                cancellationToken
            );

            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<PlayerOutputModel>(player);
        }
    }
}