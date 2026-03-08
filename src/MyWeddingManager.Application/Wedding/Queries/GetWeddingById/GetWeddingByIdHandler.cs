using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts;
using MyWeddingManager.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace src.MyWeddingManager.Application.Wedding.Queries.GetWedding
{
    public class GetWeddingByIdHandler
    {
        private readonly IWeddingRepository weddingRepository;

        public GetWeddingByIdHandler(IWeddingRepository weddingRepository)
        {
            this.weddingRepository = weddingRepository;
        }

        public async Task<GetWeddingOutput> HandleAsync(int id)
        {
            var wedding = await weddingRepository.GetWeddingById(id);
            if (wedding == null)
                return null!;

            return new GetWeddingOutput
            {
                Id = wedding.Id,
                Title = wedding.Title,
                Date = wedding.Date ?? DateTime.MinValue,
                TotalAmount = wedding.GetTotalAmount()
            };
        }
    }
}