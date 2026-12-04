using System.Net.Http.Json;
using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.Interfaces;

namespace FootballApi.Services;

public class FootballApiService(HttpClient httpClient) : IFootballApiService
{
    public async Task<FbaPlayerOutputModel?> GetPlayerById(int externalId)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?player={externalId}"
        );

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaPlayerOutputModel>();
    }

    public async Task<FbaPlayerOutputModel?> SearchPlayer(string name)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?search={name}"
        );
        
        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaPlayerOutputModel>();
    }
}