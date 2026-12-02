using AgentPro.Domain.constants;

namespace AgentPro_backend.Player.Contracts
{
    public record PlayerOutputModel
    {
        public required string Id { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public int? Height { get; init; }
        public int? Weight { get; init; }
        public required PreferredFoot PreferredFoot { get; init; }
        public required string Country { get; init; }
        public required int TransferValue { get; init; }
        
     
    }
}