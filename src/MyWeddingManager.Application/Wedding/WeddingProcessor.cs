
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById;

namespace MyWeddingManager.Application.Wedding
{
    public class WeddingProcessor(GetWeddingByIdHandler getWeddingByIdHandler)
    {
        public readonly GetWeddingByIdHandler GetWeddingByIdHandler = getWeddingByIdHandler;
    }
}