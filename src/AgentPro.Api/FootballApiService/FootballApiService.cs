using AgentPro_backend.FootballApiService.Contract;
using AgentPro_backend.FootballApiService.Interfaces;

namespace AgentPro_backend.FootballApiService;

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