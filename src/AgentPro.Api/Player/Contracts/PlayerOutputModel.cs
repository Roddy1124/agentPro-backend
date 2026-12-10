using AgentPro.Domain.Enums;

namespace AgentPro_backend.Player.Contracts
{
    public record PlayerOutputModel
    {
        public required string Id { get; init; }
        public string? FirstName { get; init; }
        public required string LastName { get; init; }
        public string? Age { get; init; }
        public string? Height { get; init; }
        public string? Weight { get; init; }
        public PreferredFoot? PreferredFoot { get; init; }
        public required string Nationality { get; init; }
        public int? TransferValue { get; init; }
        public PlayerPosition? Position { get; init; }
        public string? CurrentClubName { get; init; }
    }
}