using Microsoft.EntityFrameworkCore;
using myWeddingManager_backend.Interfaces;
using myWeddingManager_backend.Wedding.Contracts;
using MyWeddingManager.Infrastructure;
using MyWeddingManager.Infrastructure.Database;

namespace myWeddingManager_backend.Repositories
{
    public class WeddingRepository(MyWeddingManagerDbContext dbContext) : IWeddingRepository
    {
        
        public async Task<MyWeddingManager.Domain.Entities.Wedding?> GetWeddingById(string id)
        {
           var wedding = await dbContext.Weddings
            .Include(w => w.Expenses)
            .Include(w => w.Tables)
            .Include(w => w.Guests)
            .FirstOrDefaultAsync(w => w.Id == id);

           return wedding;
        }
    }
}