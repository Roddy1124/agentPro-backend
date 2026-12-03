using System.Text.Json;
using AgentPro_backend.FootballApiService.Models;

namespace AgentPro_backend.FootballApiService.Contract;

public class FbaPlayerOutputModel
{
    public string? Get { get; set; }
    public Dictionary<string, string>? Parameters { get; set; }
    public JsonElement Errors { get; set; }
    public int Results { get; set; }
    public FbaPagingModel? Paging { get; set; }
    public List<FbaPlayerResponseModel>? Response { get; set; }
}