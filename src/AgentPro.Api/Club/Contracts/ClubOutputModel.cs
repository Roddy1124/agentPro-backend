namespace AgentPro_backend.Club.Contracts;

public class ClubOutputModel
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public required string Country { get; init; }
    public string? StadiumName { get; init; }
    public int? ExternalId { get; init; }
}