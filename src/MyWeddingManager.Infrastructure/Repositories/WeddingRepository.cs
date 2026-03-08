
using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Domain;
using MyWeddingManager.Infrastructure.Interfaces;

namespace MyWeddingManager.Infrastructure.Repositories
{
    public class WeddingRepository : IWeddingRepository
    {
        MyWeddingManagerDbContext dbContext;

        public WeddingRepository(MyWeddingManagerDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Wedding?> GetWeddingById(int id)
        {
            return await dbContext.Weddings
            .Include(t => t.Expenses)
            .FirstOrDefaultAsync(w => w.Id == id);
        }
    }
}