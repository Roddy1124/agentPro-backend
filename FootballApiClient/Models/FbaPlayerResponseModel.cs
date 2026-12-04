namespace FootballApi.Models;

public class FbaPlayerResponseModel
{
    public FbaPlayerModel? Player { get; set; }
    public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}