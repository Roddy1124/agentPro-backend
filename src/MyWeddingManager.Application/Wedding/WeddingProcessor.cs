
using src.MyWeddingManager.Application.Wedding.Queries.GetWedding;

namespace src.MyWeddingManager.Application.Wedding
{
    public class WeddingProcessor
    {
        public readonly GetWeddingByIdHandler GetWeddingByIdHandler;
        public WeddingProcessor(GetWeddingByIdHandler getWeddingByIdHandler)
        {
            GetWeddingByIdHandler = getWeddingByIdHandler;
        }



    }
}