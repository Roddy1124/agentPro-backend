using FootballApi.Contracts;

namespace FootballApi.Interfaces;

public interface IFootballApiService
{
    Task<FbaPlayerOutputModel?> GetPlayerById(int externalId);
    Task<FbaPlayerOutputModel?> SearchPlayer(string name);
}