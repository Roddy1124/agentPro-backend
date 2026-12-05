using AgentPro_backend.Player.Contracts;
using AgentPro.Infrastructure.Database;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AgentPro_backend.Player.Commands;

public static class UpdatePlayerById
{
    public record Command(string Id, PlayerInputModel InputModel) : IRequest<GetPlayerByIdOutputModel>;
    
    public class Handler(AgentProDbContext dbContext, IMapper mapper)
        : IRequestHandler<Command, GetPlayerByIdOutputModel>
    {
        public async Task<GetPlayerByIdOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var player = await dbContext.Players
                .FirstOrDefaultAsync(
                    p => p.Id == request.Id,
                    cancellationToken);

            if (player == null)
                throw new KeyNotFoundException("Player not found");
            
            var inputModel = request.InputModel;;
            
            player.UpdatePlayer(
                inputModel.FirstName, 
                inputModel.LastName, 
                inputModel.Height, 
                inputModel.Weight, 
                inputModel.PreferredFoot,
                inputModel.Nationality,
                inputModel.TransferValue,
                inputModel.Position,
                inputModel.ClubId
                );
          
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return mapper.Map<GetPlayerByIdOutputModel>(player);
        }
    }
}