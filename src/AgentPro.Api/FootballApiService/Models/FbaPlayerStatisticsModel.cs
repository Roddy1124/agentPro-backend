using AgentPro_backend.FootballApiService.Models;

namespace AgentPro_backend.FootballApiService.Contract;

public class FbaPlayerStatisticsModel
{
    public FbaTeamModel? Team { get; set; }
    public FbaLeagueModel? League { get; set; }
    public FbaGamesModel? Games { get; set; }
    public FbaSubstitutesModel? Substitutes { get; set; }
    public FbaShotsModel? Shots { get; set; }
    public FbaGoalsModel? Goals { get; set; }
    public FbaPassesModel? Passes { get; set; }
    public FbaTacklesModel? Tackles { get; set; }
    public FbaDuelsModel? Duels { get; set; }
    public FbaDribblesModel? Dribbles { get; set; }
    public FbaFoulsModel? Fouls { get; set; }
    public FbaCardsModel? Cards { get; set; }
    public FbaPenaltyModel? Penalty { get; set; }
}