namespace AgentPro_backend.FootballApiService.Models;

public class FbaPlayerResponseModel
{
    public FbaPlayerModel? Player { get; set; }
    public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}