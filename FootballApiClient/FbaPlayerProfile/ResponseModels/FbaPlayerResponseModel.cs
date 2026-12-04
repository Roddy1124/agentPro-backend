namespace FootballApi.FbaPlayerProfile.ResponseModels;

public class FbaPlayerResponseModel
{
    public FbaPlayerModel? Player { get; set; }
    public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}