namespace AgentPro_backend.PlayerStats.Contracts;

public class PlayerStatsOutputModel
{
    public required string Season { get; init; }
    public required int NbMatchs { get; init; }
    public required int NbGoals { get; init; }
    public required int NbAssists { get; init; }
}