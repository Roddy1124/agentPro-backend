using MyWeddingManager.Domain;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Infrastructure.Interfaces
{
    public interface IWeddingRepository
    {
        public Task<Wedding?> GetWeddingById(int id);
    }
}