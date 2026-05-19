using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using myWeddingManager_backend.Interfaces;
using myWeddingManager_backend.Wedding.Contracts;
using MyWeddingManager.Infrastructure.Database;

namespace myWeddingManager_backend.Wedding.Queries;
 
public static class GetWeddingById {
    public record Query(string Id) : IRequest<GetWeddingByIdOutputModel>;

    public class Handler(MyWeddingManagerDbContext dbContext, IMapper mapper)
        : IRequestHandler<Query, GetWeddingByIdOutputModel>
    {
        public async Task<GetWeddingByIdOutputModel> Handle(Query request, CancellationToken cancellationToken)
        {
            var wedding = await dbContext.Weddings
                .Include(w => w.Expenses)
                .Include(w => w.Tables)
                .Include(w => w.Guests)
                .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken: cancellationToken);
            
            if (wedding == null)
                return null!;

            return mapper.Map<GetWeddingByIdOutputModel>(wedding);
        }
    }
}
