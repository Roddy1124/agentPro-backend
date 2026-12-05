using System.Net.Http.Json;
using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaPlayerProfile.ResponseModels;
using FootballApi.Interfaces;
using FootballApi.utils;

namespace FootballApi.Services;

public class FootballApiService(HttpClient httpClient) : IFootballApiService
{

    public async Task<FbaApiResponse<FbaPlayerOutputModel>> GetPlayerById(int externalId)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?player={externalId}"
        );

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaApiResponse<FbaPlayerOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }

    public async Task<FbaApiResponse<FbaPlayerOutputModel>>SearchPlayer(string name)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?search={name}"
        );
        
        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaApiResponse<FbaPlayerOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }
}