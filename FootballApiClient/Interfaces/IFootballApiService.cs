using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaPlayerProfile.ResponseModels;
using FootballApi.utils;

namespace FootballApi.Interfaces;

public interface IFootballApiService
{
    Task<FbaApiResponse<FbaPlayerProfileOutputModel>> GetPlayerById(int externalId);
    Task<FbaApiResponse<FbaPlayerProfileOutputModel>>SearchPlayer(string name);
}