namespace AgentPro.Domain.Entities;

public class PlayerStats : BaseEntity
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Season { get; private set; }
    public int NbMatchs { get; private set; }
    public int NbGoals { get; private set; }
    public int NbAssists { get; private set; }
    public string PlayerId { get; private set; }
    public Player Player { get; private set; }

    private PlayerStats(string id)
    {
        Id = id;
    } // EF Core

    public PlayerStats(string season, int nbMatchs, int nbGoals, int nbAssists, string playerId)
    {
        Season = season;
        NbMatchs = nbMatchs;
        NbGoals = nbGoals;
        NbAssists = nbAssists;
        PlayerId = playerId;
    }
}