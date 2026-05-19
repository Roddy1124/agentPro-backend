using AutoMapper;
using MediatR;
using myWeddingManager_backend.Interfaces;
using myWeddingManager_backend.Wedding.Contracts;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Database;

namespace myWeddingManager_backend.Wedding.Commands;

public static class CreateWedding
{
    public record Command(WeddingInputModel WeddingInputModel) : IRequest<WeddingOutputModel>;
    
    public class Handler(MyWeddingManagerDbContext dbContext,  IMapper mapper) : IRequestHandler<Command, WeddingOutputModel>
    {
        public async Task<WeddingOutputModel> Handle(Command request, CancellationToken cancellationToken)
        {
            var wedding = mapper.Map<MyWeddingManager.Domain.Entities.Wedding>(request.WeddingInputModel);
            await dbContext.Weddings.AddAsync(wedding, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return mapper.Map<WeddingOutputModel>(wedding);
        }
    }
}