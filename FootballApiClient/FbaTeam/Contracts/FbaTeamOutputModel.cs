using FootballApi.FbaTeam.Models;

namespace FootballApi.FbaTeam.Contracts;

public class FbaTeamOutputModel
{
    public FbaTeamModel? Team { get; set; }
    public FbaTeamVenueModel? Venue { get; set; }
}