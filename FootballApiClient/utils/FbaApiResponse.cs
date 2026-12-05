using System.Text.Json;
using FootballApi.FbaPlayerProfile.ResponseModels;

namespace FootballApi.utils;

public class FbaApiResponse<T>
{
    public string? Get { get; set; }

    public Dictionary<string, string>? Parameters { get; set; }

    public JsonElement Errors { get; set; }

    public int Results { get; set; }

    public FbaPagingModel? Paging { get; set; }

    public List<T> Response { get; set; } = new();
}