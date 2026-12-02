using AgentPro.Domain.constants;

namespace AgentPro_backend.Guest.Contracts;

public class GuestInputModel
{
    public required string FirstName { get; init; }
    public string? LastName { get; init; }
    public required GuestStatus Status { get; init; } = GuestStatus.Maybe;
    public string? TableId { get; set; }
    public required string WeddingId { get; init; }
}