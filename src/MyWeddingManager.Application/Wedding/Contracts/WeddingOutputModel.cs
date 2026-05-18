namespace MyWeddingManager.Application.Wedding.Contracts
{
    public record WeddingOutputModel
    {
        public required string Title { get; init; }
        
        public DateTime? Date { get; init; }
    }
}