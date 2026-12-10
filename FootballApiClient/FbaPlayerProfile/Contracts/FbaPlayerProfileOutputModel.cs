using System.Text.Json;
using FootballApi.FbaPlayerProfile.Models;

namespace FootballApi.FbaPlayerProfile.Contracts;

public class FbaPlayerProfileOutputModel
{
    public FbaPlayerProfileModel? Player { get; set; }
   // public List<FbaPlayerStatisticsModel>? Statistics { get; set; }
}