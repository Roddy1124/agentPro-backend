using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaTeam.Contracts;
using FootballApi.utils;

namespace FootballApi.Interfaces;

public interface IFootballApiService
{
    Task<FbaApiResponse<FbaPlayerProfileOutputModel>> GetPlayerById(int externalId);
    Task<FbaApiResponse<FbaPlayerProfileOutputModel>>SearchPlayers(string name);
    Task<FbaApiResponse<FbaTeamOutputModel>> GetTeamById(int externalId);
    Task<FbaApiResponse<FbaTeamOutputModel>>SearchTeams(string name);
}