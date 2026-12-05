using System.Text.Json;
using FootballApi.FbaPlayerProfile.ResponseModels;

namespace FootballApi.FbaPlayerProfile.Contracts;

public class FbaPlayerProfileOutputModel
{
    public FbaPlayerProfileModel? Player { get; set; }
   // public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}