using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaPlayerProfile.ResponseModels;
using FootballApi.utils;

namespace FootballApi.Interfaces;

public interface IFootballApiService
{
    Task<FbaApiResponse<FbaPlayerOutputModel>> GetPlayerById(int externalId);
    Task<FbaApiResponse<FbaPlayerOutputModel>>SearchPlayer(string name);
}