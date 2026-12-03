using AgentPro.Domain.Enums;

namespace AgentPro_backend.Player.Contracts
{
    public record PlayerOutputModel
    {
        public required string Id { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public string? Height { get; init; }
        public string? Weight { get; init; }
        public PreferredFoot? PreferredFoot { get; init; }
        public required string Country { get; init; }
        public required int TransferValue { get; init; }
    }
}