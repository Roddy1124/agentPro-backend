using System.Net.Http.Json;
using FootballApi.FbaPlayerProfile.Contracts;
using FootballApi.FbaTeam.Contracts;
using FootballApi.Interfaces;
using FootballApi.utils;

namespace FootballApi.Services;

public class FootballApiService(HttpClient httpClient) : IFootballApiService
{

    public async Task<FbaApiResponse<FbaPlayerProfileOutputModel>> GetPlayerById(int externalId)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?player={externalId}"
        );

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaApiResponse<FbaPlayerProfileOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }

    public async Task<FbaApiResponse<FbaPlayerProfileOutputModel>>SearchPlayers(string name)
    {
        var response = await httpClient.GetAsync(
            $"players/profiles?search={name}"
        );
        
        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FbaApiResponse<FbaPlayerProfileOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }

    public async Task<FbaApiResponse<FbaTeamOutputModel>> GetTeamById(int externalId)
    {
        var response = await httpClient.GetAsync( $"teams?id={externalId}");
        
        response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<FbaApiResponse<FbaTeamOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }

    public async Task<FbaApiResponse<FbaTeamOutputModel>> SearchTeams(string name)
    {
        var response = await httpClient.GetAsync(
            $"teams?search={name}"
        );
        
        response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<FbaApiResponse<FbaTeamOutputModel>>() 
               ?? throw new InvalidOperationException("The API returned an empty response.");
    }
}