namespace myWeddingManager_backend.Interfaces
{
    public interface IWeddingRepository
    {
        public Task<MyWeddingManager.Domain.Entities.Wedding?> GetWeddingById(string id);
    }
}