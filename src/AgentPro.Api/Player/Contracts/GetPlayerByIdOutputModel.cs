using AgentPro_backend.PlayerContract.Contracts;
using AgentPro_backend.PlayerStats.Contracts;
using AgentPro.Domain.constants;

namespace AgentPro_backend.Player.Contracts
{
    public record GetPlayerByIdOutputModel
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public int? Height { get; init; }
        public int? Weight { get; init; }
        public required PreferredFoot PreferredFoot { get; init; }
        public required string Country { get; init; }
        public required int TransferValue { get; init; }
        
        public List<PlayerStatsOutputModel> Stats { get; init; } = [];
        public List<PlayerContractOutputModel> Contracts { get; init; } = [];


    }
}