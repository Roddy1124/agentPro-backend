namespace AgentPro_backend.Club.Contracts;

public class ClubOutputModel
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Country { get; init; }
    public int? ExternalId { get; init; }
}