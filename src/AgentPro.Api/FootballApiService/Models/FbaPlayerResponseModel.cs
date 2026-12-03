namespace AgentPro_backend.FootballApiService.Contract;

public class FbaPlayerResponseModel
{
    public FbaPlayerModel? Player { get; set; }
    public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}