namespace myWeddingManager_backend.Wedding.Contracts
{
    public record WeddingOutputModel
    {
        public required string Id { get; init; }
        
        public required string Title { get; init; } 
        
        public required DateTime Date { get; init; }
    }
}