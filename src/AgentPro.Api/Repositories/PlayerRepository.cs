
using AgentPro.Infrastructure.Database;

namespace AgentPro_backend.Repositories
{
    public class PlayerRepository(AgentProDbContext dbContext)
    {

        /*public async Task<AgentPro.Domain.Entities.Wedding?> GetWeddingById(string id)
        {
           var wedding = await dbContext.Weddings
            .Include(w => w.Expenses)
            .Include(w => w.Tables)
            .Include(w => w.Guests)
            .FirstOrDefaultAsync(w => w.Id == id);

           return wedding;
        }*/

        /*public async Task Add(AgentPro.Domain.Entities.Player player)
        {
            await dbContext.Players.AddAsync(player);
        }*/
    }
}