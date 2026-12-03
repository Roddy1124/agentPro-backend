using AgentPro_backend.FootballApiService.Contract;

namespace AgentPro_backend.FootballApiService.Interfaces;

public interface IFootballApiService
{
    Task<FbaPlayerOutputModel?> GetPlayerById(int id, int season);
    Task<FbaPlayerOutputModel?> SearchPlayer(string name);
}