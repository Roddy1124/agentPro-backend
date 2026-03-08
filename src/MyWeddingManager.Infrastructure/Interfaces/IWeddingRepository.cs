using MyWeddingManager.Domain;

namespace MyWeddingManager.Infrastructure.Interfaces
{
    public interface IWeddingRepository
    {
        public Task<Wedding?> GetWeddingById(int id);
    }
}