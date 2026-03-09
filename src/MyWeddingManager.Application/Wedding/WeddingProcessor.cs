
using src.MyWeddingManager.Application.Wedding.Queries.GetWedding;

namespace MyWeddingManager.Application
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