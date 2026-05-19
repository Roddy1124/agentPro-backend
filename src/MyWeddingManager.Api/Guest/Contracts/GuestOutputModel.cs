namespace MyWeddingManager.Application.Guest.Contracts
{
    public record GuestOutputModel
    {
        public required string Firstname { get; init; }
        public string? Lastname { get; init; }
        public required string Status { get; init; }
    }
}