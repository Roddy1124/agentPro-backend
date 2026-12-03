using AgentPro_backend.PlayerContract.Contracts;
using AgentPro_backend.PlayerStats.Contracts;
using AgentPro.Domain.Enums;

namespace AgentPro_backend.Player.Contracts
{
    public record GetPlayerByIdOutputModel
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public string? Height { get; init; }
        public string? Weight { get; init; }
        public required PreferredFoot PreferredFoot { get; init; }
        public required string Country { get; init; }
        public required int TransferValue { get; init; }
        
        public List<PlayerStatsOutputModel> Stats { get; init; } = [];
        public List<PlayerContractOutputModel> Contracts { get; init; } = [];


    }
}