
using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Domain;
using MyWeddingManager.Domain.Entities;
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
            .Include(w => w.Expenses)
            .Include(w => w.Tables)
            .Include(w => w.Guests)
            .FirstOrDefaultAsync(w => w.Id == id);
        }
    }
}